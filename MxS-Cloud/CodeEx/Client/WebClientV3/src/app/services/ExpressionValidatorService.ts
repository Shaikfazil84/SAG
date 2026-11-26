import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';
import { CommunicationService } from './communication.service';
import { Injectable } from '@angular/core';

@Injectable({
    providedIn: 'root'
})
export class ExpressionValidatorService {
    private validParameters: string[] = [];
    private excludedPatterns: string[] = ['$', '@', '#', '"', '`', ';', '{', '}', '\\'];

    constructor(private _communicationService: CommunicationService) {
        this.getASAEquationsDatadetails();
    }

    validateExpression(expression: string | null): { isValid: boolean; message: string } {
        if (expression == null) {
            return { isValid: false, message: 'The expression is not valid' };
        }

        if (!expression || expression.trim() === '') {
            return { isValid: false, message: 'The expression cannot be empty' };
        }

        let message = '';

        const cleanedExpression = expression.replace(/\r\n|\r|\n/g, '');

        const validationResult = this.isExpressionValid(cleanedExpression);

        if (validationResult.isValid) {
            const expressionParameters = Array.from(
                cleanedExpression.matchAll(/\[([^\]]*)\]/g)
            ).map(match => match[1]);

            for (const expressionParameter of expressionParameters) {
                if (!this.validParameters.includes(expressionParameter)) {
                    const expressionValue = parseFloat(expressionParameter);
                    const isNumeric = !isNaN(expressionValue) && isFinite(expressionValue);

                    if (!isNumeric) {
                        message += expressionParameter + ' is not a valid parameter\n';
                    }
                }
            }

            if (!message || message.trim() === '') {
                return { isValid: true, message: '' };
            } else {
                return { isValid: false, message: 'The expression is not valid\n' + message };
            }
        } else {
            return { isValid: false, message: 'The expression is not valid\n' + validationResult.errorMessage };
        }
    }

    private isExpressionValid(expression: string): { isValid: boolean; errorMessage: string } {
        let errorMessage = '';

        if (!expression) {
            return { isValid: false, errorMessage: '' };
        }

        if (this.excludedPatterns.some(pattern => expression.includes(pattern))) {
            return { isValid: false, errorMessage: '' };
        }

        if (!this.isDecimalValid(expression)) {
            return { isValid: false, errorMessage: '' };
        }

        if (!this.isBracketCountValid(expression)) {
            return { isValid: false, errorMessage: '' };
        }

        const hasErrors = this.hasExpressionErrors(expression);
        if (hasErrors.hasError) {
            errorMessage = hasErrors.errorMessage;
            return { isValid: false, errorMessage: errorMessage };
        }

        return { isValid: true, errorMessage: '' };
    }

    private hasExpressionErrors(expression: string): { hasError: boolean; errorMessage: string } {
        try {
            const adjacentParametersPattern = /\]\s*\[/;
            if (adjacentParametersPattern.test(expression)) {
                return { 
                    hasError: true, 
                    errorMessage: 'Invalid expression syntax' 
                };
            }
            
            return { hasError: false, errorMessage: '' };
        } catch (error: any) {
            return { hasError: true, errorMessage: error.message || 'Expression error' };
        }
    }

    private isDecimalValid(expression: string): boolean {
        if (!expression.includes('.')) {
            return true;
        }
        if (expression.startsWith('.') || expression.endsWith('.')) {
            return false;
        }

        const chars = expression.split('');
        for (let i = 0; i < chars.length; i++) {
            if (chars[i] === '.') {
                const prevChar = i > 0 ? chars[i - 1] : undefined;
                const nextChar = i < chars.length - 1 ? chars[i + 1] : undefined;

                if (!this.isDigit(prevChar) || !this.isDigit(nextChar)) {
                    return false;
                }
            }
        }

        return true;
    }

    private isBracketCountValid(expression: string): boolean {
        const openBrackets = (expression.match(/\[/g) || []).length;
        const closeBrackets = (expression.match(/\]/g) || []).length;

        return openBrackets === closeBrackets;
    }

    private isDigit(char: string | undefined): boolean {
        if (char === undefined) {
            return false;
        }
        return /^\d$/.test(char);
    }


    validateRuleExpressions(expression1: string, expression2: string): boolean {
        const combinedExpression = `(${expression1}) == (${expression2})`;
        const validationResult = this.validateExpression(combinedExpression);
        return validationResult.isValid;
    }

    getASAEquationsDatadetails() {
        this._communicationService.getASAEquationsData().subscribe((data: any) => {
            if (Array.isArray(data)) {
                this.validParameters = data.map((param: string) => {
                    return param.replace(/^\[|\]$/g, '');
                });
            } else {
                this.validParameters = [];
            }
        });
    }
}

export function expressionValidator(validatorService: ExpressionValidatorService): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
        const value = control.value;
        if (typeof value === 'string' && value) {
            const result = validatorService.validateExpression(value);
            if (!result.isValid) {
                return { expressionInvalid: result.message };
            }
        }
        return null;
    };
}
