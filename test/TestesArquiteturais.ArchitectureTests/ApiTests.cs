using Microsoft.AspNetCore.Mvc;
using NetArchTest.Rules;
using System.Reflection;

namespace com.tchars.TestesArquiteturais.ArchitectureTests
{
    public class ApiTests
    {
        private readonly Types _type;

        public ApiTests()
        {
            _type = Types.InAssembly(Assembly.Load("com.tchars.TestesArquiteturais.API"));
        }

        [Fact]
        public void Todas_Controllers_Devem_Terminar_Em_Controller()
        {
            // Arrange
            var types = _type;

            // Act
            var result = types
                            .That().Inherit(typeof(ControllerBase))
                            .Should()
                            .HaveNameEndingWith("Controller")
                            .GetResult();

            // Assert
            Assert.True(result.IsSuccessful);
        }
    }
}
