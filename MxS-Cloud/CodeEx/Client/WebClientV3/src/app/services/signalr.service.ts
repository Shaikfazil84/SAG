import { EventEmitter, Injectable } from "@angular/core";
import { HubConnection, HubConnectionBuilder, HubConnectionState, LogLevel } from "@microsoft/signalr";
import { BehaviorSubject } from "rxjs";
import { environment } from "../../environments/environment";
import { MxSSaveCallerEnum } from "../enums/MxSSaveCallerEnum";

@Injectable({
  providedIn: 'root'
})
export class SignalRService {
  private isServerConnectedSubject = new BehaviorSubject<boolean>(false);
  isServerConnected$ = this.isServerConnectedSubject.asObservable();

  private isLocalServerConnectedSubject = new BehaviorSubject<boolean>(false);
  isLocalServerConnected$ = this.isLocalServerConnectedSubject.asObservable();

  ThirdPartyWell = new EventEmitter<any>();
  WellStateChanged = new EventEmitter<any>();
  SimpleReceived = new EventEmitter<string>();
  SimpleReceivedWithAudioContext = new EventEmitter<{ wellId: string, saveCallerEnum?: MxSSaveCallerEnum }>();
  NewWellRecieved = new EventEmitter<string>();
  unPinWellId = new EventEmitter<string>();
  On3MWDResourecUpdate = new EventEmitter<any>();
  localServerConnectionStatus = new EventEmitter<boolean>();
  isSaveWellClicked = new EventEmitter<boolean>();

  nofityAudioAlertForDepth = new EventEmitter<{ wellId: string, saveCallerEnum?: number }>();
  wellDataUpdatedForAudio = new EventEmitter<string>(); // Emits wellId when well data is fully updated
  IfsCompleted = new EventEmitter<{ wellId: string; sessionId: string; runId: string; mwdCount: number; finalCount: number }>();
  IfsApprovalChanged = new EventEmitter<{ wellId: string; sessionId: string; isApproved: boolean }>();

  private mainConnection: HubConnection;
  private localConnection: HubConnection;
  public signalRUrl: string = environment.signalRUrl;
  public localSignalRUrl: string = environment.localSignalRUrl;
  public agentState: any;
  private retryCount = 0;
  private mainRetryCount = 0;
  private connectionStatus: any = true;
  private mainKeepAliveInterval: any;
  private localKeepAliveInterval: any;
  private visibilityChangeHandler: () => void;
  private shouldUseLocalConnection: boolean = false;

  // Web Workers are not throttled by background-tab policies, so this ticker
  // keeps firing every 30s even when the tab is hidden. That keeps the existing
  // socket alive and avoids reconnects (which would lose server-side pin state).
  // If the worker fails to start (e.g. CSP), we silently fall back to the
  // original setInterval behavior below.
  private keepAliveWorker: Worker | null = null;

  constructor() {
    this.startKeepAliveWorker();
    this.createMainConnection();
    // Local connection created only for internal users via enableLocalConnection()
    this.setupVisibilityHandler();
  }

  private startKeepAliveWorker(): void {
    try {
      this.keepAliveWorker = new Worker(new URL('./keep-alive.worker', import.meta.url));
      this.keepAliveWorker.addEventListener('message', () => this.onKeepAliveTick());
      this.keepAliveWorker.postMessage('start');
    } catch {
      this.keepAliveWorker = null;
    }
  }

  private onKeepAliveTick(): void {
    if (this.mainConnection && this.mainConnection.state === HubConnectionState.Connected) {
      this.mainConnection.send('KeepAlive').catch(err => {
        console.error('KeepAlive error: ', err);
        this.updateConnectionStatus(false);
      });
    }
    }

  // Call this method for internal users to enable local SignalR
  public enableLocalConnection(): void {
    if (!this.shouldUseLocalConnection) {
      this.shouldUseLocalConnection = true;
      this.createLocalServerConnection();
    }
  }

  /**
   * Browser background tab throttling causes setInterval keepalives to fire late,
   * letting the server's 100s timeout drop the connection before our 60s interval runs.
   * When the tab becomes visible again we immediately check and reconnect if needed,
   * then re-pin any wells so the server resumes sending OnSimpleReceive events.
   */
  private setupVisibilityHandler(): void {
    this.visibilityChangeHandler = () => {
      if (document.visibilityState === 'visible') {
        // Reconnect main hub if it dropped while the tab was hidden
        if (!this.isMainConnected()) {
          console.log('Tab became visible — main SignalR disconnected, reconnecting...');
          this.mainRetryCount = 0; // Reset retry counter for fresh attempts
          this.connectionStatus = false;
          this.startMainConnection();
        } else {
          // Connection still alive — send an immediate keepalive to reset the server timeout
          this.mainConnection.send('KeepAlive').catch(err => {
            console.error('KeepAlive on visibility error:', err);
            this.updateConnectionStatus(false);
            this.retryMainConnection();
          });
        }

        // Reconnect local hub if it dropped while the tab was hidden (internal users only)
        if (this.shouldUseLocalConnection) {
          if (!this.isLocalConnected()) {
            console.log('Tab became visible — local SignalR disconnected, reconnecting...');
            this.retryCount = 0; // Reset retry counter for fresh attempts
            this.startLocalServerConnection();
          } else {
            // Connection still alive — send an immediate keepalive to reset the server timeout
            this.localConnection.send('KeepAlive').catch(err => {
              console.error('Local KeepAlive on visibility error:', err);
              this.updateLocalServerConnectionStatus(false);
              this.retryLocalConnection();
            });
          }
        }
      }
    };
    document.addEventListener('visibilitychange', this.visibilityChangeHandler);
  }

  private createMainConnection() {
    this.mainConnection = new HubConnectionBuilder()
      .withUrl(this.signalRUrl)
      .build();

    this.mainConnection.on('OnSimpleReceive', (wellId, saveCallerEnum) => {
      this.SimpleReceived.emit(wellId);
      this.SimpleReceivedWithAudioContext.emit({ wellId, saveCallerEnum });
    });

    this.mainConnection.on('On3MWDResourecUpdate', (payload, updateAction) => {
      this.On3MWDResourecUpdate.emit([payload, updateAction]);
    });

    this.mainConnection.on('OnWellStateChange', (updatePayload: any) => {
      if (updatePayload.updateTypeAction == 4 && updatePayload.updateType == 1) {
        this.WellStateChanged.emit(updatePayload);
      }
    });

    this.mainConnection.on('OnNewWellUpdate', (wellName: any) => {
      this.NewWellRecieved.emit(wellName);
    });

    this.mainConnection.on('OnIfsComplete', (wellId: string, sessionId: string, runId: string, mwdCount: number, finalCount: number) => {
      this.IfsCompleted.emit({ wellId, sessionId, runId, mwdCount, finalCount });
    });

    this.mainConnection.on('OnIfsApprovalChanged', (wellId: string, sessionId: string, isApproved: boolean) => {
      this.IfsApprovalChanged.emit({ wellId, sessionId, isApproved });
    });

    this.mainConnection.onclose(error => {
      console.error("Main connection closed due to error: ", error);
      this.updateConnectionStatus(false);
      this.retryMainConnection();
    });

    this.startMainConnection();
  }

  private startMainConnection(): void {
    this.mainConnection.serverTimeoutInMilliseconds = 100000;
    this.mainConnection
      .start()
      .then(() => {
        if (this.mainKeepAliveInterval) clearInterval(this.mainKeepAliveInterval);
        // Fallback setInterval used ONLY when the Web Worker is unavailable.
        // The worker (when running) drives keepalives via onKeepAliveTick().
        if (!this.keepAliveWorker) {
          this.mainKeepAliveInterval = setInterval(() => {
            if (document.visibilityState === 'hidden') {
              // Tab is hidden — skip this tick; the visibility handler will reconnect when tab shows.
              return;
            }
            this.mainConnection.send('KeepAlive').catch(err => {
              console.error('KeepAlive error: ', err);
              this.updateConnectionStatus(false);
            });
          }, 30000);
        }
        console.log('Main Hub connection started');
        this.updateConnectionStatus(true);
        this.mainRetryCount = 0;
        // Always re-pin wells on (re)connect so the server resumes OnSimpleReceive events.
        // This covers both initial connect and recovery after a background-tab disconnect.
        const listOfPinnedWells: { Id: string, Name: string }[] = JSON.parse(localStorage.getItem('listOfPinnedWells')) || [];
        if (listOfPinnedWells.length > 0) {
          const pinnedWellIds = listOfPinnedWells.map(x => x.Id);
          console.log('Re-pinning wells after connect:', pinnedWellIds);
          this.pinWell(pinnedWellIds);
        }
      })
      .catch(err => {
        console.error('Error while establishing main connection, retrying...', err);
        this.updateConnectionStatus(false);
        this.retryMainConnection();
      });
  }

  private updateConnectionStatus(isConnected: boolean): void {
    this.isServerConnectedSubject.next(isConnected);
    localStorage.setItem('isServerConnected', isConnected.toString());
  }

  private retryMainConnection(): void {
    // Infinite retries with exponential backoff (capped at 30s)
    // Allows automatic recovery when servers come back online
    const delay = Math.min(1000 * Math.pow(2, this.mainRetryCount), 30000);
    this.mainRetryCount++;
    console.log(`Main connection retry attempt ${this.mainRetryCount} in ${delay}ms`);
    setTimeout(() => {
      if (!this.isMainConnected()) {
        this.connectionStatus = false;
        this.startMainConnection();
      }
    }, delay);
  }

  private isMainConnected(): boolean {
    return this.mainConnection && this.mainConnection.state === HubConnectionState.Connected;
  }

  private createLocalServerConnection() {
    this.localConnection = new HubConnectionBuilder()
      .withUrl(this.localSignalRUrl)
      .configureLogging(LogLevel.None)
      .build();

    this.localConnection.on('OnSimpleReceive', (wellId, saveCallerEnum) => {
      this.SimpleReceived.emit(wellId);
      this.SimpleReceivedWithAudioContext.emit({ wellId, saveCallerEnum });
    });

    this.localConnection.on('On3MWDResourecUpdate', (payload, updateAction) => {
      this.On3MWDResourecUpdate.emit([payload, updateAction]);
    });

    this.localConnection.on('OnWellStateChange', (updatePayload: any) => {
      if (updatePayload.updateTypeAction == 4 && updatePayload.updateType == 1) {
        this.WellStateChanged.emit(updatePayload.id);
      }
    });

    this.localConnection.on('IfsProcessingComplete', (description: string, success: boolean, mwdCount: number, finalCount: number, message: string) => {
      if (success) {
        this.IfsCompleted.emit({ wellId: '', sessionId: '', runId: '', mwdCount, finalCount });
      }
    });

    this.localConnection.onclose(error => {
      // Only log if it was a previously working connection (not initial failure)
      if (this.retryCount === 0) {
        console.warn("Local connection closed due to error: ", error);
      }
      this.updateLocalServerConnectionStatus(false);
      this.retryLocalConnection();
    });

    this.startLocalServerConnection();
  }

  private startLocalServerConnection(): void {
    this.localConnection.serverTimeoutInMilliseconds = 100000;
    this.localConnection
      .start()
      .then(() => {
        if (this.localKeepAliveInterval) clearInterval(this.localKeepAliveInterval);
        // No keepalive needed for local SignalR.
        console.log('Local Hub connection started');
        this.updateLocalServerConnectionStatus(true);
        this.retryCount = 0; // Reset retry counter on successful connection
      })
      .catch(err => {
        // Only log error on first attempt to avoid console spam when local server is offline
        if (this.retryCount === 0) {
          console.warn('Local server not available, will keep retrying in background...', err.message || err);
        }
        this.updateLocalServerConnectionStatus(false);
        this.retryLocalConnection();
      });
  }

  private updateLocalServerConnectionStatus(isConnected: boolean): void {
    this.isLocalServerConnectedSubject.next(isConnected);
    localStorage.setItem('isLocalServerConnected', isConnected.toString());
  }

  private retryLocalConnection(): void {
    // Infinite retries with exponential backoff (capped at 30s)
    // Allows automatic recovery when local server comes back online
    const delay = Math.min(1000 * Math.pow(2, this.retryCount), 30000);
    this.retryCount++;
    // Log first 5 attempts, then every 10th to reduce console noise
    if (this.retryCount <= 5 || this.retryCount % 10 === 0) {
      console.log(`Local connection retry attempt ${this.retryCount} in ${delay}ms`);
    }
    setTimeout(() => {
      if (!this.isLocalConnected()) {
        this.startLocalServerConnection();
      }
    }, delay);
  }

  private isLocalConnected(): boolean {
    return this.shouldUseLocalConnection && this.localConnection && this.localConnection.state === HubConnectionState.Connected;
  }

  public async pinWell(wellIdList: string[]): Promise<void> {
    if (this.mainConnection.state === 'Connected') {
      this.invokePinWell(wellIdList);
    } else if (this.mainConnection.state === 'Disconnected') {
      try {
        await this.mainConnection.start();
        this.invokePinWell(wellIdList);
      } catch (err) {
        console.error('Connection error: ', err);
      }
    } else {
        this.mainConnection.onclose(() => {
        this.mainConnection.start()
          .then(() => this.invokePinWell(wellIdList))
          .catch(err => console.error('Error starting connection: ', err));
      });
    }
  }
  
  private invokePinWell(wellIdList: string[]): void {
    this.mainConnection.invoke("PinWell", wellIdList)
      .catch(err => console.error('PinWell error: ', err));
  }
  
  

  public unPinWell(wellId: string): void {
    this.unPinWellId.emit(wellId);
    this.mainConnection.invoke("UnpinWell", wellId).catch(err => console.error('UnpinWell error: ', err));
  }

  public Stop(wellId: string): void {
    this.unPinWell(wellId);
    this.mainConnection.stop().catch(err => console.error('Stop error: ', err));
    if (this.shouldUseLocalConnection && this.localConnection) {
      this.localConnection.stop().catch(err => console.error('Local Stop error: ', err));
    }
  }

  public destroy(): void {
    if (this.visibilityChangeHandler) {
      document.removeEventListener('visibilitychange', this.visibilityChangeHandler);
    }
    if (this.mainKeepAliveInterval) clearInterval(this.mainKeepAliveInterval);
    if (this.localKeepAliveInterval) clearInterval(this.localKeepAliveInterval);
    if (this.keepAliveWorker) {
      try { this.keepAliveWorker.postMessage('stop'); this.keepAliveWorker.terminate(); } catch { /* noop */ }
      this.keepAliveWorker = null;
    }
  }
}
