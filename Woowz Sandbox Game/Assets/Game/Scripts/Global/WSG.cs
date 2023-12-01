#region Using
using System;
using UnityEngine;
#endregion

namespace WSG
{
    public static class Get
    {
        public static Camera Camera = Camera.main;
    }
    public static class Base
    {

        public static T C<T>(this GameObject obj)
        {
            return obj.GetComponent<T>();
        }

        public static GameObject G(this GameObject obj, string child)
        {
            return obj.C<Transform>().Find(child).gameObject;
        }

        public static GameObject G(this Component com, string child)
        {
            return com.gameObject.C<Transform>().Find(child).gameObject;
        }

        public static GameObject P(this GameObject obj)
        {
            return obj.C<Transform>().parent.gameObject;
        }

        public static GameObject P(this Component com)
        {
            return com.gameObject.C<Transform>().parent.gameObject;
        }
    }

}