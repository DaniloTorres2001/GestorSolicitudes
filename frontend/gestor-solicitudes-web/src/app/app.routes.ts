import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth-guard';

import { Login } from './auth/login/login';
import { Layout } from './shared/layout/layout';
import { Dashboard } from './dashboard/dashboard';
import { SolicitudList } from './solicitudes/solicitud-list/solicitud-list';
import { SolicitudForm } from './solicitudes/solicitud-form/solicitud-form';
import { SolicitudDetail } from './solicitudes/solicitud-detail/solicitud-detail';

export const routes: Routes = [
    {
        path: 'login',
        component: Login
    },
    {
        path: '',
        component: Layout,
        canActivate: [authGuard],
        children: [
            { path: 'dashboard', component: Dashboard },
            { path: 'solicitudes', component: SolicitudList },
            { path: 'solicitudes/nueva', component: SolicitudForm },
            { path: 'solicitudes/:id/editar', component: SolicitudForm },
            { path: 'solicitudes/:id', component: SolicitudDetail },
            { path: '', redirectTo: 'dashboard', pathMatch: 'full' }
        ]
    },
    {
        path: '**',
        redirectTo: 'login'
    }
];