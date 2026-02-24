using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using PowerCalc_JuhászFábiánTibor;

namespace PowerCalcAndTest
{
    [TestClass]
    public class PowerCalculatorTests
    {
        // 1
        [TestMethod]
        public void TestPositiveExponent()
        {
            double result = PowerCalculator.CalculatePower(2, 3);
            Assert.AreEqual(8, result);
        }
        // 2
        [TestMethod]
        public void TestZeroExponent()
        {
            double result = PowerCalculator.CalculatePower(5, 0);
            Assert.AreEqual(1, result);
        }
        // 3
        [TestMethod]
        public void TestNegativeExponent()
        {
            double result = PowerCalculator.CalculatePower(2, -2);
            Assert.AreEqual(0.25, result);
        }
        // 4
        [TestMethod]
        public void TestZeroBasePositiveExponent()
        {
            double result = PowerCalculator.CalculatePower(0, 5);
            Assert.AreEqual(0, result);
        }
        // 5
        [TestMethod]
        public void TestZeroBaseZeroExponent()
        {
            double result = PowerCalculator.CalculatePower(0, 0);
            Assert.AreEqual(1, result);
        }
        // 6
        [TestMethod]
        public void TestOneBaseAnyExponent()
        {
            double result = PowerCalculator.CalculatePower(1, 100);
            Assert.AreEqual(1, result);
        }
        // 7
        [TestMethod]
        public void TestNegativeBaseEvenExponent()
        {
            double result = PowerCalculator.CalculatePower(-3, 4);
            Assert.AreEqual(81, result);
        }
        //8
        [TestMethod]
        public void TestNegativeBaseOddExponent()
        {
            double result = PowerCalculator.CalculatePower(-2, 3);
            Assert.AreEqual(-8, result);
        }
        //9
        [TestMethod]
        public void TestNegativeBaseNegativeExponent()
        {
            double result = PowerCalculator.CalculatePower(-2, -2);
            Assert.AreEqual(0.25, result);
        }
    }
}
