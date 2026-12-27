using System;
using System.Linq;
using System.Reflection;

namespace EventDesk.Tests
{
    /// <summary>
    /// A small test runner that needs no NuGet packages: it runs every public method of
    /// ServiceTests and StorageTests, each on a new object, and prints the result.
    /// </summary>
    public static class Program
    {
        public static int Main()
        {
            int failed = 0, passed = 0;
            foreach (Type type in new[] { typeof(ServiceTests), typeof(StorageTests) })
            {
                foreach (MethodInfo test in type.GetMethods().Where(m => m.DeclaringType == type))
                {
                    try
                    {
                        test.Invoke(Activator.CreateInstance(type), null);
                        passed++;
                        Console.WriteLine("PASS  " + test.Name);
                    }
                    catch (TargetInvocationException ex)
                    {
                        failed++;
                        Console.WriteLine("FAIL  " + test.Name + ": " + ex.InnerException.Message);
                    }
                }
            }
            Console.WriteLine();
            Console.WriteLine(passed + " passed, " + failed + " failed");
            return failed == 0 ? 0 : 1;
        }
    }

    public static class Expect
    {
        public static void Equal<T>(T expected, T actual)
        {
            if (!Equals(expected, actual)) throw new Exception("expected " + expected + " but got " + actual);
        }

        public static T Throws<T>(Action action) where T : Exception
        {
            try { action(); }
            catch (T ex) { return ex; }
            throw new Exception("expected " + typeof(T).Name + " but nothing was thrown");
        }
    }
}
