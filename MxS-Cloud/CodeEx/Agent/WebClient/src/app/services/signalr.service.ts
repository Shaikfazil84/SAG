import { Injectable, EventEmitter } from '@angular/core';
import { HubConnection, HubConnectionBuilder, HubConnectionState } from '@microsoft/signalr';
import { environment } from '../../environments/environment';
import { BehaviorSubject, ReplaySubject } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class SignalRService {

  private connectionEstablishedSubject = new BehaviorSubject<boolean>(false);
  connectionEstablished$ = this.connectionEstablishedSubject.asObservable();

  public isServerConnectedSubject = new BehaviorSubject<boolean>(false);
  isServerConnected$ = this.isServerConnectedSubject.asObservable();

  logMessagesSubject$ = new ReplaySubject<any>(10);
  public currentWellInfoEvnt: EventEmitter<any> = new EventEmitter();
  AudioStatusSubject$ = new EventEmitter<any>();
  public ifsProcessingCompleteEvnt: EventEmitter<any> = new EventEmitter();

  private connection: HubConnection;
  public signalRUrl: string = environment.signalRUrl;

  private reconnecting: boolean = false;

  constructor() {
    this.createConnection();
    this.startConnection();
    this.signalRConnector();
  }

  private createConnection() {
    this.isServerConnectedSubject.next(true);
    this.connection = new HubConnectionBuilder()
      .withUrl(this.signalRUrl)
      .build();

    this.connection.onclose(error => {
      console.log("Disconnected. Reconnecting...");
      this.handleDisconnect();
    });
  }

  private handleDisconnect() {
    console.log("Handling disconnection...");
    this.connectionEstablishedSubject.next(false);
    this.isServerConnectedSubject.next(false);
    localStorage.setItem('isServerConnected', 'false');
    this.reconnecting = false;

    setTimeout(() => this.startConnection(), 60000);
  }

  private async startConnection(): Promise<void> {
    if (this.connection.state !== HubConnectionState.Disconnected || this.reconnecting) {
      return;
    }

    this.reconnecting = true;

    try {
      console.log("Starting connection...");
      this.connection.serverTimeoutInMilliseconds = 100000;
      await this.connection.start();
      console.log("Connection established.");
      this.setupConnection();
    } catch (error) {
      console.error('Error while establishing connection:', error);
      this.handleDisconnect();
    } finally {
      this.reconnecting = false;
    }
  }

  private signalRConnector() {
    setInterval(() => {
      if (!this.isConnected()) {
        setTimeout(() => {
          window.location.reload();
        }, 5000);

        this.startConnection();
      }
    }, 5000);
  }

  private isConnected(): boolean {
    return this.connection != null && this.connection.state === HubConnectionState.Connected;
  }

  private setupConnection() {
    this.connectionEstablishedSubject.next(true);
    this.isServerConnectedSubject.next(true);
    localStorage.setItem('isServerConnected', 'true');

    this.setupEventListeners();
  }

  private setupEventListeners() {
    this.connection.on("OnSimpleReceive", username => {
      localStorage.setItem('isServerConnected', 'true');
    });

    this.connection.on('BroadcastAgentMessageData', (message, saveCallerEnum) => {
      console.log('Received message:', message);
      this.logMessagesSubject$.next(message); 
    });

    this.connection.on('playAudioStatus', (message, saveCallerEnum) => {
      this.AudioStatusSubject$.emit(message);
    });

    this.connection.on('BroadcastactiveWellRunData', (payload, updateAction) => {
      this.currentWellInfoEvnt.emit(payload);
    });

    this.connection.on('IfsProcessingComplete', (description, success, mwdCount, finalCount, message) => {
      this.ifsProcessingCompleteEvnt.emit({ description, success, mwdCount, finalCount, message });
    });
  }
}
