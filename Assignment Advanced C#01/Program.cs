namespace Assignment_Advanced_C_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region What is a generic class? Why use generics?
            /* A generic class is a class that can work with different data types without specifying a specific type when the class is defined.

            Why use generics?

           * Code reusability.
           * Type safety.
           * Avoid unnecessary casting.
           * Better performance because it can avoid boxing/unboxing for value types. */
            #endregion
            #region What are multiple type parameters?
            /* Multiple type parameters mean that a generic class or method can have more than one type parameter.

            For example:

            Pair<TKey, TValue>

            Here:

           * TKey represents the key type.
           * TValue represents the value type.*/
            #endregion
            #region What is a generic interface?
            /* A generic interface is an interface that uses a type parameter, allowing it to work with different data types.

            For example:

            IRepository<T>

            The T represents the type that the repository works with.*/
            #endregion
            #region What does the default keyword do in generics?
            /* The default keyword returns the default value of a type.

          Examples:

         * default(int) → 0
         * default(bool) → false
         * default(string) → null
         * For a reference type → null*/
            #endregion
            #region What is covariance? Explain the out keyword
            /* Covariance allows a generic type to use a more derived type where a less derived type is expected.

            The out keyword is used for covariance in generic interfaces and delegates.*/
            #endregion
            #region What is contravariance? Explain the in keyword
            /* Contravariance allows a generic type to use a less derived type where a more derived type is expected.

            The in keyword is used for contravariance in generic interfaces and delegates.*/
            #endregion
            #region MyRegion

            #endregion
        }
    }
}
