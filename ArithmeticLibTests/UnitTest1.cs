using ArithematicLib;

namespace ArithmeticLibTests
{
    public class UnitTest1
    {
        private readonly ArithmeticLib _lib = new ArithmeticLib();

        [Fact]
        public void SumOfTwoNumbers_ReturnsCorrectSum()
        {
            Assert.Equal(7, _lib.SumOfTwoNumbers(3, 4));
        }

        [Fact]
        public void DifferenceOfTwoNumbers_ReturnsCorrectDifference()
        {
            Assert.Equal(1, _lib.DifferenceOfTwoNumbers(5, 4));
        }

        [Fact]
        public void ProductOfTwoNumbers_ReturnsCorrectProduct()
        {
            Assert.Equal(20, _lib.ProductOfTwoNumbers(5, 4));
        }

        [Fact]
        public void DivisionOfTwoNumbers_ReturnsCorrectQuotient()
        {
            Assert.Equal(2.5, _lib.DivisionOfTwoNumbers(5, 2));
        }

        [Fact]
        public void DivisionOfTwoNumbers_ThrowsOnDivideByZero()
        {
            Assert.Throws<DivideByZeroException>(() => _lib.DivisionOfTwoNumbers(5, 0));
        }
    }

}