import { Component, signal } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';

import { DrawerModule } from 'primeng/drawer';
import { Button } from 'primeng/button';

@Component({
  selector: 'app-sidebar',
  imports: [RouterLink, RouterLinkActive, DrawerModule, Button],
  templateUrl: './sidebar.html',
  styleUrl: './sidebar.css',
})
export class Sidebar {
  protected readonly isCollapsed = signal(false);

  protected toggleSidebar(): void {
    this.isCollapsed.update(value => !value);
  }
}



