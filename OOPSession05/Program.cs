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

        }
    }
}
