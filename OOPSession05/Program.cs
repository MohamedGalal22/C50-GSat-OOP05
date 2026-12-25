using System.Reflection.Metadata;
using System.Runtime.ConstrainedExecution;
using System.Runtime.Intrinsics.X86;
using System.Timers;
using System.Xml.Linq;

namespace OOPSession05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Part 01 — Theoretical Questions

            #region Q1 Object Copying
            //a) What happens when you assign one object variable to another object variable? 
            //Answer: no copy of the object is created. Instead, the reference (memory address) is copied.
            //As a result, both variables point to the exact same object in memory(on the heap).

            //b) Does assigning one object to another create a new object? Explain.
            //Answer: No.
            //Why?

            //When you create a class instance with new, the object lives on the heap, and the variable stores only
            //a reference(memory address) pointing to that object.

            //When you write Shipment s2 = s1;:
            //(1)Only the reference is copied from s1 to s2.
            //(2)No constructor runs, and no new memory is allocated on the heap for a second object.
            //(3)Both variables end up pointing to the exact same single object in memory.

            //c) What is the difference between copying an object and copying its reference?
            //Answer: Copying a reference duplicates only the pointer (memory address) to an existing object,
            //whereas copying an object allocates a new object in memory and duplicates its state (either shallowly or deeply).
            #endregion

            #region Q2 Shallow Copy vs Deep Copy 
            //a) What is a Shallow Copy?
            //Answer: A Shallow Copy creates a new top-level object in memory and copies all of its fields,
            //without recursively copying the objects that any reference-type fields point to.

            //b) What is a Deep Copy?
            //Answer: A Deep Copy creates a completely independent duplicate of an object and recursively creates new copies of
            //every nested reference-type object it holds.
            //As a result, the original object and the copy share no mutable references in memory—modifying a top - level field,
            //a nested object, or a collection on the copy has zero effect on the original.

            //c) What happens to reference-type members when a Shallow Copy is created?
            //Answer: Reference types (class, arrays, Lists): Only the reference (memory address) is copied, so both
            //the original and the copy point to the same inner object. (Strings are an exception because they
            //are immutable—reassigning a string points the copy to a new string instead of mutating the original.).

            //d) What happens to reference-type members when a Deep Copy is created?
            //Answer: Reference types (class, arrays, Lists): A new instance is allocated for each nested object,
            //and its contents are copied over as well (instead of just copying the memory address).

            //e) Give one situation where Deep Copy would be safer than Shallow Copy.
            //Answer: A Deep Copy is safer than a Shallow Copy whenever you clone an object that contains mutable
            //reference-type members (such as a List, dictionary, array, or nested class object) and you need to edit
            //the copy without corrupting the original. 
            #endregion

            #region Q3 Static Members
            //a) What is a static field, and how is it different from an instance field ?
            //Answer: A (static field) belongs to the type (class) itself rather than to any specific object,
            //so one single copy is shared across all instances of that class.
            //An (instance field) belongs to each individual object,
            //so every instance created with new gets its own separate copy. 

            //b) What is a static method? Can a static method directly access instance members?
            //Answer: A static method is a method that belongs to the class (type) itself rather than to any specific object
            //instance. You call it using the class name
            //Can a static method directly access instance members?
            //Answer: No.
            //static method cannot directly access instance fields, properties, or methods, and it cannot use the this keyword.

            //c) What is a static constructor, and when is it executed ?
            //Answer: A static constructor is a special parameterless constructor declared with the static keyword used to
            //initialize static fields/data of a class or struct once. Unlike an instance constructor,
            //it has no access modifiers (public, private, etc.), cannot take parameters, and cannot be called directly.
            //When Is It Executed?
            //Answer: The CLR executes a static constructor at most once per type(per application domain),
            //automatically before the first use of that type.

            //d) What is a static class? Can you create an object from a static class? 
            //Answer: A static class is a class declared with the static keyword that can contain only static members
            //(static fields, properties, methods, events, and a static constructor) and cannot be inherited from (it is implicitly sealed).
            //Can you create an object from a static class?
            //Answer: No.
            //You cannot instantiate a static class with new, Because it has no instance state or instance constructors,
            //all access happens directly through the class name.
            #endregion

            #region Q4 Extension Methods
            //a) What is an Extension Method?
            //Answer: An Extension Method in C# is a special kind of static method that lets you "add" new methods to an
            //existing type (such as a class, struct, interface, or built-in type like string or int) without modifying its
            //source code, recompiling it, or creating a derived subclass.
            //Even though it is defined as a static method inside a static class, you can call it as if it were an instance
            //method on the extended type.

            //b) What keyword must be used in the first parameter of an extension method?
            //Answer: The this keyword.

            //c) Where must an extension method be declared?
            //Answer: An extension method must be declared as a static method inside a top-level,non-generic static class.

            //d) Can an extension method access private members of the class it extends? 
            //Answer: No. An extension method cannot access private or protected members of the class it extends.
            #endregion


            #region Q5 Partial Classes and Partial Methods
            //a) What is a Partial Class?
            //Answer: A Partial Class in C# is a class whose definition is split across two or more source files (or sections
            //within the same file) using the partial keyword.

            //b) Why would a developer split one class into multiple files?
            //(1) Separating Auto-Generated Code from Hand-Written Code.
            //(2) Reducing Merge Conflicts on Teams.
            //(3) Improving Readability & Organization.
            //(4) Keeping Interfaces or Contracts Clean.

            //c) What is a Partial Method?
            //Answer: A Partial Method is a method declared inside a partial class (or partial struct) whose implementation is
            //optional. One part defines the signature with the partial keyword, and another part—or a source generator—may
            //optionally provide the body.

            //d) What happens if a declared partial method has no implementation? 
            //Answer: If a declared partial method has no implementing body, what happens depends on how it was declared:
            // (1) Classic partial method(void, no access modifier / implicitly private, no out parameters):
            //The compiler erases both the method declaration and every call site to it during compilation.
            // (2) Explicitly accessible or non-void partial method (C# 9+):
            //If you give it an access modifier(such as public, internal, or private), a non-void return type,
            //or out parameters, an implementation is mandatory.
            #endregion

        }
    }
}
