using Xunit;
using Konsolenrechner2;
using System;

namespace Konsolenrechner.UnitTests
{
    public class RechnerTests
    {
        [Fact]
        public void Addiere_Works()
        {
            Assert.Equal(8, Rechner.Addiere(5,3));
        }

        [Fact]
        public void Subtrahiere_Works()
        {
            Assert.Equal(7, Rechner.Subtrahiere(10,3));
            Assert.Equal(-7, Rechner.Subtrahiere(3,10));
        }

        [Fact]
        public void Multipliziere_Works()
        {
            Assert.Equal(20, Rechner.Multipliziere(4,5));
            Assert.Equal(0, Rechner.Multipliziere(0,100));
        }

        [Fact]
        public void Dividiere_Works()
        {
            Assert.Equal(5.0, Rechner.Dividiere(15.0,3.0));
            Assert.Equal(2.5, Rechner.Dividiere(10.0,4.0));
        }

        [Fact]
        public void Potenzieren_Works()
        {
            Assert.Equal(8.0, Rechner.Potenzieren(2,3));
            Assert.Equal(1.0, Rechner.Potenzieren(5,0));
        }

        [Fact]
        public void WurzelZiehen_Works()
        {
            Assert.Equal(3.0, Math.Round(Rechner.WurzelZiehen(9,2),2));
            Assert.Equal(2.0, Math.Round(Rechner.WurzelZiehen(8,3),2));
        }

        [Fact]
        public void Fakultaet_Works()
        {
            Assert.Equal(120, Rechner.Fakultaet(5));
            Assert.Equal(1, Rechner.Fakultaet(0));
        }

        [Fact]
        public void Trigonometrie_Works()
        {
            Assert.Equal(Math.Sin(30 * Math.PI / 180), Rechner.Sin(30));
            Assert.Equal(Math.Cos(60 * Math.PI / 180), Rechner.Cos(60));
        }

        [Fact]
        public void Logarithmen_Works()
        {
            Assert.Equal(Math.Log(2.718281828459045), Math.Round(Rechner.LogNatuerlich(Math.E),9));
            Assert.Equal(Math.Log10(100), Rechner.LogZehner(100));
        }

        [Fact]
        public void Prozent_Works()
        {
            Assert.Equal(50.0, Rechner.Prozent(100,50));
        }
    }
}
