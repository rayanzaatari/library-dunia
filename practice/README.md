# OOP practice

## Encapsulation

 In  a class LibraryItem, we wrote Title{ get; } and dont write set because the set used to assign a value 
,but get used to retrieve a value or read it, also we remove the set method to protect the data and prevent
objects from changing the value and the title is assinged only once  through the constructor.

## Inheritance

Dvd is a type of LibraryItem , so it inherits its attributes and methods without needing to rewrite 
them inside the Dvd class.The Dvd inherits the Title from LibraryItem without needing to declare it again.

## Polymorphism

Since the foreach loop goes through each item in the library, and each item knows its actual type whether
its Book or Dvd, also the loop calls item.LoanDays, and each object returns its own value 14 for book and 
5 for Titanic.

## Abstraction 

Since the LibraryItem is an abstract class, so we cannot create an object directly from it using new,also
LibraryItem forces every class to implement the LoanDays method .


