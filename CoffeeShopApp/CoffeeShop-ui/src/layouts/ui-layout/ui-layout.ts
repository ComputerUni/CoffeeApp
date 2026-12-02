import { Component } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
import { NgPlural } from '@angular/common';

@Component({
  imports: [RouterLink, RouterOutlet, NgPlural],
  selector: 'app-ui-layout',
  styleUrl: './ui-layout.css',
  templateUrl: './ui-layout.html',
})
export class UiLayout {}
