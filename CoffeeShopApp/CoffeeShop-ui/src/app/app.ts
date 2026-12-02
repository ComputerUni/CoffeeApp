import { Component, signal } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
import { User } from '../models/user';
import { Home } from '../ui-components/home/home';

@Component({
  imports: [RouterOutlet, RouterLink, Home],
  selector: 'app-component',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  // firstName:string = 'Mehmet Kadir'
  // lastName:string = "Güngör"
  // age:number = 23

  // user = {
  //   firstName: "Mehmet Kadir",
  //   lastName: "Güngör",
  //   age: 23
  // }

  user1: User = {
    id: 5,
    firstName: 'Mehmet Kadir',
    lastName: 'Güngör',
    age: 23,
  };

  user2: User = {
    id: 8,
    firstName: 'İrem',
    lastName: 'Tunalı',
    age: 23,
  };

  user3: User = {
    id: 13,
    firstName: 'Ahmed',
    lastName: 'Güngör',
    age: 10,
  };

  userList: User[] = [this.user1, this.user2, this.user3];
}
