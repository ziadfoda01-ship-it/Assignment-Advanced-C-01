//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace Assignment_Advanced_C_01
//{
//    internal class Pair <Teky,Tvalue>
//    {
//        Teky teky;
//        Tvalue tvalue;
//        public Pair(Teky teky, Tvalue tvalue)
//        {
//            this.teky = teky;
//            this.tvalue = tvalue;

//        }
//        #region Q7
//        public class structConstraint<T> where T : struct { }
        
       

//        #endregion
//        #region Q8
//        public class ClassConstraint<T> where T : class { }
//        #endregion
//        #region Q9
//        public class NewConstraint<T> where T : new()
//        {
//            public T CreatInstance()
//            {
//                return new T();
//            }
//        }
//        #endregion
//        #region Q10
//        public class INterFaceConstraint<T> where T : IComparable<T> { }
//        #endregion
//        #region Q11
//        public class BaseConstraint<T> where T : Animal { }
//        #endregion
//        #region Q12
//        public class MultipleConstraint<T> where T : Animal,IComparable<T> { }
//        #endregion


//    }
//}
