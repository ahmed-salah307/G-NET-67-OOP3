namespace G_NET_67_OOP3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            /*
             a) Composition => The Department relies on the University for its existence. If the university is deleted, departments are destroyed too

             b) Association=> The Driver uses a Car, but does not own it, They exist independently

              c) Inheritance => (IS-A): A Dog is a specific type of Animal

            d) Aggregation => The Players can exist independently of the Team Deleting the team doesn't destroy the players

            e) Dependency  => The method depends on the Logger temporarily as a parameter during its execution
             
             */
            #endregion
            #region Q2
            /*
             a)

               Yes, a child class in a different assembly can access a protected field through inheritance 

               No, it cannot be accessed through an object instance from outside the class hierarchy

            b)

             protected internal: Accessible anywhere within the same assembly OR in derived classes in other assemblies (OR relationship)

           private protected: Accessible ONLY within the containing class OR derived classes that are in the same assembly (AND relationship)

              c)

              When applied to a class: Prevents other classes from inheriting from it

               When applied to a method: Prevents derived classes from overriding that specific method (must be used with override)

             d)

             Yes, you can create an object using new. The sealed keyword only stops inheritance, not instantiation
             
             */
            #endregion
        }
    }
}
