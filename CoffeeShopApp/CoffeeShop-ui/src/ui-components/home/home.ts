import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Carousel } from '../carousel/carousel';
import { About } from '../about/about';
import { Testimonial } from '../testimonial/testimonial';
import { Reservation } from '../reservation/reservation';
import { Menu } from '../menu/menu';
import { Service } from '../service/service';
import { Offer } from '../offer/offer';

@Component({
  imports: [RouterLink, Carousel, About, Testimonial, Reservation, Menu, Service, Offer],
  selector: 'app-home',
  styleUrl: './home.css',
  templateUrl: './home.html',
})
export class Home {}
