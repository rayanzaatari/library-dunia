# OOP practice

## Encapsulation

Encapsulation protects data by restricting direct access to fields. Using private fields prevents other classes from changing the data incorrectly.
Read-only properties allow data to be assigned during construction without allowing unwanted modifications later.

## Inheritance

Dvd is a type of LibraryItem , so it inherits its attributes and methods without needing to rewrite 
them inside the Dvd class.The Dvd inherits the Title from LibraryItem without needing to declare it again.

## Polymorphism

Since the foreach loop goes through each item in the library, and each item knows its actual type whether
its Book or Dvd, also the loop calls item.LoanDays, and each object returns its own value 14 for book and 
5 for Titanic.Polymorphism allows different types of LibraryItem, such as Book and Dvd, to be treated through the same parent class.
Each type can provide its own implementation of LoanDays.

## Abstraction 

Since the LibraryItem is an abstract class, so we cannot create an object directly from it using new,also
LibraryItem forces every class to implement the LoanDays method .


