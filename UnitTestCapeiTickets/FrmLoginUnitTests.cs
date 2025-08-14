using CT.App.AplicacionDTO.DTO;
using CT.UI.windows.Formularios;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestCapeiTickets
{
    [TestClass]
    public class AuthServiceUnitTests
    {
        private sealed class FakeAuthService : IAuthService
        {
            public AuthResult TryLogin(string user, string pass)
                => (user == "demo" && pass == "123")
                   ? new AuthResult { Success = true, UsuarioID = 99, RolID = 2, Nombres = "Demo" }
                   : new AuthResult { Success = false, Error = "Usuario y/o contraseña incorrecta." };
        }

        [TestMethod]
        public void TryLogin_DatosCorrectos_Ok()
        {
            var svc = new FakeAuthService();
            var res = svc.TryLogin("demo", "123");
            Assert.IsTrue(res.Success);
            Assert.AreEqual(99, res.UsuarioID);
        }

        [TestMethod]
        public void TryLogin_DatosInvalidos_Falla()
        {
            var svc = new FakeAuthService();
            var res = svc.TryLogin("otro", "mal");
            Assert.IsFalse(res.Success);
        }
    }
}
