namespace Assignment05oop
{
    class Program
    {
        static void Main()
        {
            #region Part 01:Theoretical Questions
                #region Q1
                    #region What is an interface in C#?
                    // defines a contract that a class must follow. It specifies what a class can do, not how it does it.any class that signs the contract must implement all the listed methods.
                    #endregion
                    #region Why do we use interfaces instead of depending on concrete classes directly?
                    // Enable polymorphism without inheritance
                    // Remove tight coupling between classes
                    // Enable multiple inheritance (behavior)
                     #endregion
                    #region Mention at least three benefits of using interfaces.
                    //  Polymorphism
                    // Multiple implementation
                    // Deafult method
                    #endregion
                #endregion
                #region Q2
                    #region a)
                    // Both methods have Greet() methos and both IEnglishSpeaker.Greet() and IArabicSpeaker.Greet() implemented in Translator class do the exact same thing — we can't give them different behavior.
                    #endregion
                    #region b)
                    // Fix by using Explicit Implementation:
                    // class Translator : IEnglishSpeaker, IArabicSpeaker
                    // {
                    //     void IEnglishSpeaker.Greet()
                    //     {
                    //         Console.WriteLine("Hello");
                    //     }
                    //     void IArabicSpeaker.Greet()
                    //     {
                    //         Console.WriteLine("Ahlan");
                    //     }
                    // }
                    #endregion
                    #region c)
                    // No. Explicit members are hidden from the class reference. You must cast to the interface first.
                    // Translator t = new Translator();
                    // ((IEnglishSpeaker)t).Greet();
                    // ((IArabicSpeaker)t).Greet();
                    #endregion
                #endregion
                #region Q3
                    #region Explain the difference between a shallow copy and a deep copy.
                    // Shallow copy: copies the object but copies references for reference-type fields. Value type: copied independently. Reference type: shared.
                    // Deep copy copies the object and all nested objects, creating fully independent duplicates. Value type: copied independently. Reference type: new object created, implemented manually foe each reference.
                    #endregion
                    #region When would you use each one?
                    // Shallow copy: object is immutable, no nested reference state, performance is critical.
                    // Deep copy: objects must be isolated, modifications should not affect original.
                    #endregion
                    #region What is the risk of using a shallow copy when the object has reference-type fields?
                    // If the object contains reference-type fields, changing the copy may also change the original.
                    #endregion
                #endregion
                #region Q4
                    #region Output
                    // Dev - Testing
                    // QA - Testing
                    #endregion
                    #region Explain Why
                    // Shallow copy creates a new Employee, but Department is still shared. Title is independent (string is immutable → new reference), but Dept.Name change affects both
                    #endregion
                #endregion
            #endregion
        }
    }
}