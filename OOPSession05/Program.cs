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
        }
    }
}
