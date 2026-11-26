import { inject } from '@angular/core';
import { CanDeactivateFn } from '@angular/router';
import { InternalUserCommonService } from '../services/internal-user-common.service';

export interface CanComponentDeactivate {
  canDeactivate: () => boolean | Promise<boolean>;
}

export const confirmGuard: CanDeactivateFn<CanComponentDeactivate> = async (
  component: CanComponentDeactivate
) => {
  const internalUserCommonService = inject(InternalUserCommonService);
  
  // If well is not modified, allow navigation
  if (!internalUserCommonService.selectedWellDataForInternalUser?.isWellUpdated) {
    return true;
  }
  
  // Show validation-aware modal and wait for user decision
  return await internalUserCommonService.showNavigationModal();
};
