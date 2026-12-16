using Microsoft.VisualStudio.TestTools.UnitTesting;
using SportKP.Models;
using SportKP.Repositories;
using System;
using System.Threading.Tasks;

namespace SportKP.Tests
{
    [TestClass]
    public class RepositoryTests
    {
        private readonly ClubRepository _repo = new();

        [TestMethod]
        public async Task Club_CRUD_ShouldWorkEndToEnd()
        {
            string testName = "Тестовый_Клуб_" + Guid.NewGuid().ToString().Substring(0, 8);
            DateTime testDate = new DateTime(2020, 1, 1);

            int newId = await _repo.CreateAsync(testName, testDate);
            Assert.IsTrue(newId > 0, "Метод CreateAsync должен вернуть новый ID");

            var club = await _repo.GetByIdAsync(newId);
            Assert.IsNotNull(club, "Клуб должен быть найден в базе данных");
            Assert.AreEqual(testName, club.name, "Название клуба должно совпадать");
            Assert.AreEqual(testDate, club.founding_date, "Дата основания должна совпадать");

            string updatedName = testName + "_Обновлен";
            DateTime updatedDate = new DateTime(2021, 12, 31);
            await _repo.UpdateAsync(newId, updatedName, updatedDate);

            var updatedClub = await _repo.GetByIdAsync(newId);
            Assert.AreEqual(updatedName, updatedClub.name, "Название должно обновиться");
            Assert.AreEqual(updatedDate, updatedClub.founding_date, "Дата должна обновиться");

            await _repo.DeleteAsync(newId);

            var deletedClub = await _repo.GetByIdAsync(newId);
            Assert.IsNull(deletedClub, "Клуб должен быть удален из базы данных");
        }

        [TestMethod]
        public async Task Club_Create_ShouldReturnDifferentIds()
        {
            string name1 = "Клуб1_" + Guid.NewGuid().ToString().Substring(0, 5);
            string name2 = "Клуб2_" + Guid.NewGuid().ToString().Substring(0, 5);

            int id1 = await _repo.CreateAsync(name1, null);
            int id2 = await _repo.CreateAsync(name2, null);

            Assert.AreNotEqual(id1, id2, "ID разных клубов не должны совпадать");

            await _repo.DeleteAsync(id1);
            await _repo.DeleteAsync(id2);
        }

        private readonly SportRepository _sportRepo = new();
        private readonly CoachRepository _coachRepo = new();

        [TestMethod]
        public async Task Sport_CRUD_ShouldWork()
        {
            string name = "Тестовый_Вид_" + Guid.NewGuid().ToString().Substring(0, 5);
            int id = await _sportRepo.CreateAsync(name, "индивидуальный", "летний");

            var sport = (await _sportRepo.GetAllAsync()).Find(s => s.sport_id == id);
            Assert.IsNotNull(sport);
            Assert.AreEqual("индивидуальный", sport.sport_type);

            await _sportRepo.DeleteAsync(id);
        }

        [TestMethod]
        public async Task Coach_CRUD_ShouldWork()
        {
            string lastName = "Тестов_" + Guid.NewGuid().ToString().Substring(0, 5);
            int id = await _coachRepo.CreateAsync(lastName, "Иван", null, "вторая", DateTime.Today);

            var coach = (await _coachRepo.GetAllAsync()).Find(c => c.coach_id == id);
            Assert.IsNotNull(coach);
            Assert.AreEqual(lastName, coach.last_name);

            await _coachRepo.DeleteAsync(id);
        }
    }
}