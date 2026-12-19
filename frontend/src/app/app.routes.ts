import { Routes } from '@angular/router';
import { Home } from './features/home/pages/home/home';
import { Tags } from './features/tags/pages/tags/tags';

export const routes: Routes = [
    {
        path: '',
        component: Home
    },
    {
        path: 'tags',
        component: Tags
    },
    
];
