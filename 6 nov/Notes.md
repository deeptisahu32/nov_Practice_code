##### **Question 1 : What is a Property?**



A property is like a smart variable in a class. It helps you get or set values safely.



###### **🔹 Why Use Properties?**

  

To protect data using private fields.

To control how values are set or read.

To make code clean and readable.



private int age;



public int Age

{

&nbsp;   get { return age; }

&nbsp;   set { age = value; }

}



// Here, Age is a property that controls access to the age field.



🔹 Read-Only Property  (You can only read the value, not change it.)



public string Name { get; }



##### **Question 2 : 🔹 Auto-Implemented Properties ?**



Auto properties are a shortcut in C# to create properties without writing a backing field manually.



public class Person

{

&nbsp;   public string Name { get; set; }

}



Name is a property.

C# automatically creates a hidden field behind the scenes.

You can get and set the value directly.



🔸 Benefits



Less code

Cleaner and easier to read

Good for simple data storage



##### **Question 3: Indexer** 



An indexer lets you access a class like an array using square brackets \[].

It’s like giving your class the ability to use object\[index] syntax.



🔸 Key Points



Indexers use this keyword.

You can define indexers with different types (e.g., int, string).

You can have multiple indexers with different parameters (overloading).



class Book

{

&nbsp;   private Dictionary<string, string> chapters = new Dictionary<string, string>();



&nbsp;   public string this\[string title]

&nbsp;   {

&nbsp;       get { return chapters\[title]; }

&nbsp;       set { chapters\[title] = value; }

&nbsp;   }

}



1\. What keyword is used to define an indexer in a class?



Indexers use the this keyword with a parameter to define access.



2\. What does an indexer allow you to do?



Access class members using square brackets



3\. Which of the following is a correct indexer declaration?



public int this\[int i]



This is the correct syntax for declaring an indexer.



4\. Can a class have more than one indexer?



Yes, with different parameter types



5\. What is the return type of an indexer?



You can return any type based on your class design.



#### **🔹 What is Inheritance?**



Inheritance allows one class (child) to use the properties and methods of another class (parent).

It helps in code reuse and organizing programs better.



class Animal

{

&nbsp;   public void Eat() => Console.WriteLine("Eating...");

}



class Dog : Animal

{

&nbsp;   public void Bark() => Console.WriteLine("Barking...");

}



Here, Dog inherits from Animal, so it can use Eat().



**🔸 Types of Inheritance in C#**



1\. Single Inheritance

2\. Multilevel Inheritance

3\. Hierarchical Inheritance

4\. Multiple Inheritance (Not Supported Directly)





**. Single Inheritance**

One class inherits from one base class.



class A { }

class B : A { }



**. Multilevel Inheritance**

A class inherits from a class which itself inherits from another class.



class A { }

class B : A { }

class C : B { }



**. Hierarchical Inheritance**

Multiple classes inherit from a single base class.



class A { }

class B : A { }

class C : A { }



**. Multiple Inheritance (Not Supported Directly)**

C# does not support multiple inheritance with classes, but it can be done using interfaces.



interface I1 { void Method1(); }

interface I2 { void Method2(); }



class MyClass : I1, I2

{

&nbsp;   public void Method1() { }

&nbsp;   public void Method2() { }

}



1\. What is the main purpose of a property in C#?

✅ b) To control access to a field

2\. Which of the following is an auto-implemented property?

✅ a) public int Age { get; set; }





3\. What does an indexer allow you to do in a class?

✅ b) Access elements using \[]

4\. Which keyword is used to define an indexer?

✅ b) this





5\. What is inheritance used for?

✅ b) To reuse code from another class

6\. Which type of inheritance is supported using interfaces in C#?

✅ c) Multiple













