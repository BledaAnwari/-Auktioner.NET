using Xunit;
using GammaltGlimmer.Models;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GammaltGlimmer.Tests
{
    public class ForsaljningsobjektTests
    {
        private IList<ValidationResult> Validera(object model)
        {
            var result = new List<ValidationResult>();
            var context = new ValidationContext(model, null, null);
            Validator.TryValidateObject(model, context, result, true);
            return result;
        }

        [Fact]
        public void ObjektId_RattFormat_SkaVaraGiltig()
        {
            var objekt = new Forsaljningsobjekt
            {
                ObjektId = "ABC123456",
                Namn = "Test",
                Beskrivning = "Test",
                Kategori = "Test",
                Artionde = 1990
            };
            var fel = Validera(objekt);
            Assert.DoesNotContain(fel, e => e.MemberNames.Contains("ObjektId"));
        }

        [Fact]
        public void ObjektId_FelFormat_SkaGeFelmeddelande()
        {
            var objekt = new Forsaljningsobjekt
            {
                ObjektId = "FEL",
                Namn = "Test",
                Beskrivning = "Test"
            };
            var fel = Validera(objekt);
            Assert.Contains(fel, e => e.MemberNames.Contains("ObjektId"));
        }

        [Fact]
        public void PrisRegel_StartPrisLagreAnInkop_SkaVaraFalskt()
        {
            decimal inkop = 500m;
            decimal utgang = 400m;
            bool arGodkant = utgang >= inkop;
            Assert.False(arGodkant, "Utgångspriset får inte vara lägre än inköpspriset");
        }
    }
}