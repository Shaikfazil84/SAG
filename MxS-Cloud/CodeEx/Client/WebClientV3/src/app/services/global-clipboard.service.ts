import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class GlobalClipboardService {

  constructor() {}

  /**
   * Checks if the current active element is an input field where normal paste should work
   * @returns true if we're in an input field, false otherwise
   */
  public isActiveElementInputField(): boolean {
    const activeElement = document.activeElement as HTMLElement;
    
    if (!activeElement) {
      return false;
    }

    // Check for all types of input fields
    const isInputField = activeElement.tagName === 'TEXTAREA' || 
                        activeElement.tagName === 'INPUT' ||
                        activeElement.contentEditable === 'true' ||
                        activeElement.hasAttribute('contenteditable') ||
                        activeElement.getAttribute('contenteditable') === 'true';

    return isInputField;
  }

  /**
   * Determines if custom paste handling should be triggered
   * @param customContext - Additional context-specific condition (e.g., dialog is open)
   * @param targetContainer - CSS selector for the target container (e.g., '.import-survey-container')
   * @returns true if custom paste should be handled, false otherwise
   */
  public shouldHandleCustomPaste(customContext: boolean = true, targetContainer?: string): boolean {
    const activeElement = document.activeElement as HTMLElement;
    
    // Don't handle custom paste if we're in an input field
    if (this.isActiveElementInputField()) {
      return false;
    }

    // Check custom context (e.g., dialog is visible)
    if (!customContext) {
      return false;
    }

    // Check if we're in the target container if specified
    if (targetContainer && !activeElement.closest(targetContainer)) {
      return false;
    }

    return true;
  }

  /**
   * Reads text from clipboard with proper error handling
   * @returns Promise<string> - The clipboard text content
   */
  public async readClipboardText(): Promise<string> {
    try {
      const text = await navigator.clipboard.readText();
      return text;
    } catch (error) {
      console.error('Failed to read clipboard:', error);
      throw error;
    }
  }

  /**
   * Debug helper to log paste attempt details
   * @param context - Context information for debugging
   */
  public logPasteAttempt(context: string): void {
    const activeElement = document.activeElement as HTMLElement;
    
  }

  /**
   * Handles global paste event with proper checks
   * @param event - The keyboard event
   * @param customHandler - Function to call for custom paste handling
   * @param context - Context information for debugging
   * @param additionalCondition - Additional condition that must be true
   * @param targetContainer - CSS selector for target container
   */
  public handleGlobalPaste(
    event: KeyboardEvent, 
    customHandler: () => void, 
    context: string,
    additionalCondition: boolean = true,
    targetContainer?: string
  ): void {
    this.logPasteAttempt(context);

    if (this.shouldHandleCustomPaste(additionalCondition, targetContainer)) {
      event.preventDefault();
      customHandler();
    } else {
      console.warn(`Global paste handler skipped: ${context}`);
      }
  }
}