using Moq;
using NUnit.Framework;
using CuentaBancaria;


namespace BancoTest1
{

    public class UnitTest1
    {
        [Test]
        public void TC01_RetirarEfectivo_CantidadNegativa_LanzaError()
        {
            var mockAuditoria = new Mock<IServicioAuditoria>();
            var cuenta = new CuentaBancaria.CuentaBancaria(500, mockAuditoria.Object);

            Assert.Throws<ArgumentException>(() => cuenta.RetirarEfectivo(-10));
        }
        
        [Test]
        public void TC02_RetirarEfectivo_CantidadCero_LanzaArgumentException()
        {
            var mockAuditoria = new Mock<IServicioAuditoria>();
            var cuenta = new CuentaBancaria.CuentaBancaria(500, mockAuditoria.Object);

            Assert.Throws<ArgumentException>(() => cuenta.RetirarEfectivo(0));
        }
        
        [Test]
        public void TC03_RetirarEfectivo_SinComision_ActualizaSaldo()
        {
            var mockAuditoria = new Mock<IServicioAuditoria>();
            var cuenta = new CuentaBancaria.CuentaBancaria(500, mockAuditoria.Object);

            cuenta.RetirarEfectivo(20);

            Assert.Equals(480, cuenta.Saldo);
        }
        [Test]
        public void TC04_RetirarEfectivo_49Euros_SinComision()
        {
            var mockAuditoria = new Mock<IServicioAuditoria>();
            var cuenta = new CuentaBancaria.CuentaBancaria(500, mockAuditoria.Object);

            cuenta.RetirarEfectivo(49);

            Assert.Equals(451, cuenta.Saldo);
        }
        [Test]
        public void TC05_RetirarEfectivo_50Euros_Comision1()
        {
            var mockAuditoria = new Mock<IServicioAuditoria>();
            var cuenta = new CuentaBancaria.CuentaBancaria(500, mockAuditoria.Object);

            cuenta.RetirarEfectivo(50);

            Assert.Equals(449, cuenta.Saldo);

            mockAuditoria.Verify(x => x.NotificarRetirada(50), Times.Once);
        }
        [Test]
        public void TC06_RetirarEfectivo_200Euros_Comision1()
        {
            var mockAuditoria = new Mock<IServicioAuditoria>();
            var cuenta = new CuentaBancaria.CuentaBancaria(500, mockAuditoria.Object);

            cuenta.RetirarEfectivo(200);

            Assert.Equals(299, cuenta.Saldo);

            mockAuditoria.Verify(x => x.NotificarRetirada(200), Times.Once);
        }

        [Test]
        public void TC07_RetirarEfectivo_Mayor200_Comision3()
        {
            var mockAuditoria = new Mock<IServicioAuditoria>();
            var cuenta = new CuentaBancaria.CuentaBancaria(500, mockAuditoria.Object);

            cuenta.RetirarEfectivo(201);

            Assert.Equals(296, cuenta.Saldo);

            mockAuditoria.Verify(x => x.NotificarRetirada(201), Times.Once);
        }

        [Test]
        public void TC08_RetirarEfectivo_SaldoInsuficiente_LanzaError()
        {
            var mockAuditoria = new Mock<IServicioAuditoria>();
            var cuenta = new CuentaBancaria.CuentaBancaria(500, mockAuditoria.Object);

            Assert.Throws<InvalidOperationException>(() => cuenta.RetirarEfectivo(150));
        }
        [Test]
        public void TC09_RetirarEfectivo_MasDe600_LanzaInvalidOperationException()
        {
            var mockAuditoria = new Mock<IServicioAuditoria>();
            var cuenta = new CuentaBancaria.CuentaBancaria(1000, mockAuditoria.Object);

            Assert.Throws<InvalidOperationException>(() => cuenta.RetirarEfectivo(700));
        }
        [Test]
        public void RetirarEfectivo_600Euros_Comision3()
        {
            var mockAuditoria = new Mock<IServicioAuditoria>();
            var cuenta = new CuentaBancaria.CuentaBancaria(603, mockAuditoria.Object);

            cuenta.RetirarEfectivo(600);

            Assert.Equals(0, cuenta.Saldo);

            mockAuditoria.Verify(x => x.NotificarRetirada(600), Times.Once);
        }
    }
}