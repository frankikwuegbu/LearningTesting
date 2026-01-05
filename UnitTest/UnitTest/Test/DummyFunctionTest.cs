namespace UnitTest.Test;

public class DummyFunctionTest
{
    public static void DummyFunction_NameIfZero_ReturnsName()
    {
       try
        {
            //arrange
            int n = 0;
            DummyFunction dummy = new DummyFunction();

            //action
            string result = dummy.NameIfZero(n);

            //assert
            if (result == "Frank")
            {
                Console.WriteLine("PASSED: DummyFunction.DummyFunction_NameIfZero_ReturnsName");
            }
            else
            {
                Console.WriteLine("FAILED: DummyFunction.DummyFunction_NameIfZero_ReturnsName");
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
    }
}
