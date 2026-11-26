import { Injectable } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { CommunicationService } from './communication.service';

// Must match EncryptedPrefix in MxSPayloadEncryptionService.
const ENCRYPTED_PREFIX = 'enc:v1:';

@Injectable({ providedIn: 'root' })
export class PayloadEncryptionService {
  private keyPromise: Promise<CryptoKey | null> | null = null;

  constructor(private _communicationService: CommunicationService) {}

  /**
   * Returns the value wrapped as ciphertext, or unchanged when the server has no key configured
   * so that an unconfigured environment keeps working.
   */
  public async encrypt(value: string): Promise<string> {
    if (!value) {
      return value;
    }

    const key = await this.getKey();
    if (!key) {
      return value;
    }

    try {
      const cipher = await crypto.subtle.encrypt({ name: 'RSA-OAEP' }, key, new TextEncoder().encode(value));
      return ENCRYPTED_PREFIX + this.toBase64(new Uint8Array(cipher));
    } catch {
      return value;
    }
  }

  private getKey(): Promise<CryptoKey | null> {
    if (!this.keyPromise) {
      this.keyPromise = this.loadKey();
    }
    return this.keyPromise;
  }

  private async loadKey(): Promise<CryptoKey | null> {
    try {
      const response: any = await firstValueFrom(
        this._communicationService.getAdminData('/security/publickey')
      );
      const data = response?.Data;
      if (!data?.Enabled || !data?.PublicKey || !crypto?.subtle) {
        return null;
      }

      return await crypto.subtle.importKey(
        'spki',
        this.fromBase64(data.PublicKey),
        { name: 'RSA-OAEP', hash: 'SHA-256' },
        false,
        ['encrypt']
      );
    } catch {
      return null;
    }
  }

  private toBase64(bytes: Uint8Array): string {
    let binary = '';
    bytes.forEach(b => (binary += String.fromCharCode(b)));
    return btoa(binary);
  }

  private fromBase64(value: string): ArrayBuffer {
    const binary = atob(value);
    const bytes = new Uint8Array(binary.length);
    for (let i = 0; i < binary.length; i++) {
      bytes[i] = binary.charCodeAt(i);
    }
    return bytes.buffer;
  }
}
