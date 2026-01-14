
import { inject } from '@angular/core';
import { AuthService } from './services/auth.service';
import { CanActivateFn, Router } from "@angular/router";

export const authGuard: CanActivateFn = (route, state) => {
    const authService= inject(AuthService);
    const routes= inject(Router);

    if (authService.getToken()) {
        return true;
    } else {
        routes.navigate(['/login']);
        return false;
    }
     
}


