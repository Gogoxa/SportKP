using Microsoft.VisualStudio.TestTools.UnitTesting;
using SportKP; 

namespace SportKP.Tests
{
    [TestClass]
    public class SecurityTests
    {
        [TestMethod]
        public void Hash_ShouldNotBeEqualToPlainPassword()
        {
            string password = "MySecretPassword123";
            string hash = PasswordHasher.Hash(password);
            Assert.AreNotEqual(password, hash, "Хеш не должен совпадать с паролем");
        }

        [TestMethod]
        public void Hash_ShouldReturnDifferentHashes_ForSamePassword()
        {
            string password = "MySecretPassword123";
            string hash1 = PasswordHasher.Hash(password);
            string hash2 = PasswordHasher.Hash(password);
            Assert.AreNotEqual(hash1, hash2, "Хеши с солью должны быть разными");
        }

        [TestMethod]
        public void Verify_ShouldReturnTrue_ForCorrectPassword()
        {
            string password = "Test12345";
            string hash = PasswordHasher.Hash(password);
            Assert.IsTrue(PasswordHasher.Verify(password, hash), "Верификация правильного пароля должна возвращать true");
        }

        [TestMethod]
        public void Verify_ShouldReturnFalse_ForWrongPassword()
        {
            string password = "Test12345";
            string wrongPassword = "Test12346";
            string hash = PasswordHasher.Hash(password);
            Assert.IsFalse(PasswordHasher.Verify(wrongPassword, hash), "Верификация неверного пароля должна возвращать false");
        }

        [TestMethod]
        public void Verify_ShouldReturnFalse_ForEmptyPassword()
        {
            string hash = PasswordHasher.Hash("Test12345");
            Assert.IsFalse(PasswordHasher.Verify("", hash), "Пустой пароль не должен подходить");
        }

        [TestMethod]
        public void Hash_ShouldHandleLongPassword()
        {
            string longPassword = new string('a', 100);
            string hash = PasswordHasher.Hash(longPassword);
            Assert.IsTrue(PasswordHasher.Verify(longPassword, hash));
        }

        [TestMethod]
        public void Hash_ShouldHandleSpecialCharacters()
        {
            string password = "!@#$%^&*()_+{}|:<>?";
            string hash = PasswordHasher.Hash(password);
            Assert.IsTrue(PasswordHasher.Verify(password, hash));
        }
    }
}