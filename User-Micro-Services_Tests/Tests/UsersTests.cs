using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using User_Micro_Services_Application.Services;
using User_Micro_Services_Domain.Entity;
using User_Micro_Services_Domain.Interface;
using User_Micro_Services_Tests.Helpers;
using User_Micro_Services_Tests.Mock_Data;
using User_Services_Domin.Interface;
using Users_Servives_Infrastracture.DBContext;
using Users_Servives_Infrastracture.Exceptions;
using Users_Servives_Infrastracture.Repos;

namespace User_Micro_Services_Tests.Tests
{
    public class UsersTests
    {
        private readonly Mock<ICacheServices> _cacheServices;
        private readonly UserDBContext _DB;
        private readonly IUserServices _userServices;
        public UsersTests()
        {
            _cacheServices = new Mock<ICacheServices>();
            _DB = DBContextFactory.Create();
            _userServices = new UserServices(new UserRepo(_DB, _cacheServices.Object), _cacheServices.Object);
        }

        [Fact]
        public async Task Get_All_users()
        {
            //Arrange
            var mocData = new MoqData();

            var UList = await mocData.GetMockUsersAsync();
            // var options = new DbContextOptionsBuilder<UserDBContext>()
            //    .UseInMemoryDatabase("U_DB")
            //    .Options;


            //var mockCache =new Mock<ICacheServices>();
            _cacheServices.Setup(x => x.GetUsersAsync("usersList")).ReturnsAsync(UList);

            //var mockDB =new UserDBContext(options);
            //var repo= new UserRepo(null, _cacheServices.Object);
            //var repo =new IUserService();

            //Act

            var result = _userServices.GetUsersAsync();

            //Assert
            Assert.Equal(1, result.Result.Count);
            result.Should().NotBe(null);
        }

        [Fact]
        public async Task Get_User_By_Id_Should_Be_Return_Value()
        {
            //Arrange
            var mocData = new MoqData();
            var Usr = await mocData.GetMockUserAsync();
            //var options = new DbContextOptionsBuilder<UserDBContext>()
            //   .UseInMemoryDatabase("U_DB")
            //   .Options;

            // var mockCache = new Mock<ICacheServices>();
            // _cacheServices.Setup(x => x.GetUsersAsync("usersList")).ReturnsAsync(Usr);

            //var dbco = new UserDBContext(options);

            //var repo = new UserRepo(dbco, mockCache.Object);
            _DB.users.Add(Usr);
            _DB.SaveChanges();
            // _cacheServices.Setup(x => x.GetUserByIdAsync(Usr.ID)).ReturnsAsync(Usr);

            //Act
            var result = await _userServices.GetUserByIdAsync(Usr.ID);

            //Assert
            Assert.Equal(Usr.ID, result.ID);
            result.Should().NotBe(null);
            result.Should().Be(Usr);
        }

        [Fact]
        public async Task Get_User_By_Id_Should_Be_Return_Null()
        {
            //Arrange
            var mocData = new MoqData();
            var Usr = await mocData.GetMockUserAsync();

            _DB.users.Add(Usr);
            _DB.SaveChanges();
            // _cacheServices.Setup(x => x.GetUserByIdAsync(Usr.ID)).ReturnsAsync(Usr);
            //Act
            var result = await _userServices.GetUserByIdAsync(Guid.NewGuid());
            //Assert
            Assert.Null(result);
            Assert.NotEqual(Usr, result);
        }

        [Fact]
        public async Task Get_User_By_Id_Should_Be_Throw_Exception()
        {
            //Arrange
            var mocData = new MoqData();
            var Usr = await mocData.GetMockUserAsync();
            _DB.users.Add(Usr);
            _DB.SaveChanges();
            // _cacheServices.Setup(x => x.GetUserByIdAsync(Usr.ID)).ReturnsAsync(Usr);
            //Act
            Func<Task> act = async () => await _userServices.GetUserByIdAsync(Guid.Empty);
            //Assert
            await act.Should().ThrowAsync<ArgumentException>();
        }

        [Fact]
        public async Task AddUser_should_Return_User()
        {
            //Arrange
            var mocData = new MoqData();
            var Usr = await mocData.GetMockUserAsync();
            //_DB.users.Add(Usr); _DB.SaveChanges();
            //Act
            var result = await _userServices.AddUser(Usr);
            //Assert
            Assert.Equal(Usr.name, result.name);
            Assert.Equal(Usr.email, result.email);
            Assert.Equal(Usr.phone, result.phone);
            Assert.Equal(Usr.passowrd, result.passowrd);
            Assert.Equal(Usr.roleId, result.roleId);
        }

        [Fact]
        public async Task AddUser_should_Throw_Exception()
        {
            //Arrange 
            var mocData = new MoqData();
            Users usr = new Users { 
            name="",
            email=""
            };


            //Act 
            Func<Task> result=async()=>await _userServices.AddUser(usr);

            //Assert
            //Assert.Null(result);
            await result.Should().ThrowAsync<ArgumentException>();

        }

        [Fact]
        public async Task Deleteuser_should_be_returnTrue()
        {
            //Arrange
            var mock=new MoqData();
            var usr =await mock.GetMockUserAsync();
             _DB.users.Add(usr);
            await _DB.SaveChangesAsync();

            //Act
            var result = await _userServices.DeleteUser(usr.ID);

            //Assert
            Assert.True(result);
          //  Assert.Equal(usr,result)
            result.Should().BeTrue();

        }

        [Fact]
        public async Task DeleteUser_should_ThrowNullException()
        {

            //Arrange
            var mock = new MoqData();
            var usr =await mock.GetMockUserAsync();
            usr.ID=Guid.Empty;

            //Act
            Func<Task> result = async()=> await _userServices.DeleteUser(usr.ID);

            //Assert
            //  Assert.False(result);
          await result.Should().ThrowAsync<ArgumentNullException>();
        }

        [Fact]
        public async Task DeleteUser_should_Not_Found()
        {
            //Arrange
            var mock = new MoqData();
            var usr =await mock.GetMockUserAsync();
            usr.ID= Guid.NewGuid();

            //Act
            Func<Task> result = async () => await _userServices.DeleteUser(usr.ID);

            //Assert
           // Assert.False(false);
          await result.Should().ThrowAsync<UserNotFoundException>();

        }

        [Fact]
        public async Task GetUserById_should_Not_Found()
        {
            //Arrange
            var mock = new MoqData();
            var usr = await mock.GetMockUserAsync();
            usr.ID = Guid.NewGuid();

            //Act
            Func<Task> result = async () => await _userServices.GetUserByIdAsync(usr.ID);

            //Assert
            // Assert.False(false);
            await result.Should().ThrowAsync<UserNotFoundException>();
        }

        [Fact]
        public async Task UpdateUserAsync_should_Return_User()
        {
            //Arrange
            var mock =new MoqData();
            var user = await mock.GetMockUserAsync();
             _DB.users.Add(user);
             await _DB.SaveChangesAsync();

            var updateUser = new Users
            {
                ID = user.ID,
                name = "Uday",
                email = "Uday@mail.com",
                passowrd = user.passowrd,
                phone = user.phone,
                roleId = user.roleId

            };

            //Act
            var res=await _userServices.UpdateUserAsync(user.ID,updateUser);


            //Assert 
            res.Should().NotBeNull();
            res.name.Should().Be("Uday");
            res.email.Should().Be("Uday@mail.com");
            


        }
    }
}
