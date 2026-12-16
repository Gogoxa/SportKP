using Microsoft.VisualStudio.TestTools.UnitTesting;
using SportKP.Models;
using System;

namespace SportKP.Tests
{
    [TestClass]
    public class ModelTests
    {
        [TestMethod]
        public void Athlete_FullName_ShouldBeCorrect()
        {
            var athlete = new Athlete { last_name = "Иванов", first_name = "Иван", middle_name = "Иванович" };
            Assert.AreEqual("Иванов Иван Иванович", athlete.FullName);
        }

        [TestMethod]
        public void Athlete_FullName_ShouldHandleNullMiddleName()
        {
            var athlete = new Athlete { last_name = "Петров", first_name = "Петр", middle_name = null };
            Assert.AreEqual("Петров Петр", athlete.FullName);
        }

        [TestMethod]
        public void Athlete_CareerStatus_ShouldBeActive_WhenEndDateIsNull()
        {
            var athlete = new Athlete { career_end_date = null };
            Assert.AreEqual("Активен", athlete.CareerStatus);
        }

        [TestMethod]
        public void Athlete_CareerStatus_ShouldBeFinished_WhenEndDateIsSet()
        {
            var athlete = new Athlete { career_end_date = DateTime.Today };
            Assert.AreEqual("Завершил", athlete.CareerStatus);
        }

        [TestMethod]
        public void Competition_CanEdit_ShouldReturnTrue_ForFutureCompetition()
        {
            var comp = new Competition { start_date = DateTime.Today.AddDays(10) };
            Assert.IsTrue(comp.CanEdit);
        }

        [TestMethod]
        public void Competition_CanEdit_ShouldReturnFalse_ForPastCompetition()
        {
            var comp = new Competition { start_date = DateTime.Today.AddDays(-10) };
            Assert.IsFalse(comp.CanEdit);
        }

        [TestMethod]
        public void Competition_DatesDisplay_ShouldFormatCorrectly()
        {
            var comp = new Competition
            {
                start_date = new DateTime(2026, 9, 20),
                end_date = new DateTime(2026, 9, 22)
            };
            Assert.AreEqual("20.09.2026 - 22.09.2026", comp.DatesDisplay);
        }

        [TestMethod]
        public void Training_StatusDisplay_ShouldShowCorrectText()
        {
            var training = new Training { is_participating = true };
            Assert.AreEqual("Вы записаны", training.StatusDisplay);
        }

        [TestMethod]
        public void Training_ActionButtonText_ShouldChange_WhenParticipating()
        {
            var training = new Training { is_participating = true };
            Assert.AreEqual("Отменить запись", training.ActionButtonText);

            training.is_participating = false;
            Assert.AreEqual("Записаться", training.ActionButtonText);
        }

        [TestMethod]
        public void Facility_TypeDisplay_ShouldReturnHall_ForHallFields()
        {
            var facility = new Facility { area = 500, ceiling_height = 10 };
            Assert.AreEqual("Спортзал", facility.TypeDisplay);
        }

        [TestMethod]
        public void Facility_TypeDisplay_ShouldReturnCourt_ForCourtFields()
        {
            var facility = new Facility { surface_type = "резиновое" };
            Assert.AreEqual("Корт", facility.TypeDisplay);
        }

        [TestMethod]
        public void Facility_TypeDisplay_ShouldReturnStadium_ForStadiumFields()
        {
            var facility = new Facility { stands_capacity = 1000 };
            Assert.AreEqual("Стадион", facility.TypeDisplay);
        }

        [TestMethod]
        public void Facility_AddressDisplay_ShouldFormatCorrectly()
        {
            var facility = new Facility { city = "Москва", street = "Ленина", building = "10" };
            Assert.AreEqual("Москва, ул. Ленина, д. 10", facility.AddressDisplay);
        }

        [TestMethod]
        public void Club_FoundedDisplay_ShouldFormatDateCorrectly()
        {
            var club = new Club { founding_date = new DateTime(2010, 5, 15) };
            Assert.AreEqual("15.05.2010", club.FoundedDisplay);
        }

        [TestMethod]
        public void Club_FoundedDisplay_ShouldReturnDash_WhenDateIsNull()
        {
            var club = new Club { founding_date = null };
            Assert.AreEqual("—", club.FoundedDisplay);
        }
    }
}