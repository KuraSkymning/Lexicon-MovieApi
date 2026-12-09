using Moq;
using MovieApi.DomainContracts;
using MovieApi.DTOs;
using MovieApi.Models;
using MovieApi.ServiceContracts;
using MovieApi.Services;

namespace MovieServicesTests
{
    public class ActorServiceTests
    {
        [Fact]
        public async Task TestAddActor()
        {
            int actorId = 1;
            Actor? repoActor = null;

            var actorRepository = new Mock<IActorRepository>();

            actorRepository
                .Setup(repository => repository.Add(It.IsAny<Actor>()))
                .Callback((Actor a) =>
                {
                    a.Id = actorId;
                    repoActor = a;
                });

            actorRepository
                .Setup(repository => repository.GetDetailedAsync(actorId))
                .ReturnsAsync((int id) => id == actorId ? repoActor : null);

            var unitOfWork = new Mock<IUnitOfWork>();

            unitOfWork
                .SetupGet(uow => uow.Actors)
                .Returns(actorRepository.Object);

            unitOfWork
                .Setup(uow => uow.CompleteAsync())
                .Returns(Task.CompletedTask);

            ActorService service = new(unitOfWork.Object);

            ActorCreateDto actor = new()
            {
                Name = "Abc Def",
                BirthYear = 1986,
            };

            ActorDto dto = await service.Add(actor);

            Assert.Equal(1, dto.Id);
            Assert.Equal(actor.Name, dto.Name);
            Assert.Equal(actor.BirthYear, dto.BirthYear);

            ActorWithMoviesDto result = await service.Get(actorId);
            Assert.Equal(actor.Name, result.Name);
            Assert.Equal(actor.BirthYear, result.BirthYear);
        }

        [Fact]
        public async Task TestUpdateActor()
        {
            int actorId = 1;
            Actor? repoActor = new()
            {
                Id = actorId,
                Name = "Abc Def",
                BirthYear = 1998
            };

            var actorRepository = new Mock<IActorRepository>();

            actorRepository
                .Setup(repository => repository.GetAsync(actorId))
                .ReturnsAsync((int id) => id == actorId ? repoActor : null);

            actorRepository
                .Setup(repository => repository.GetDetailedAsync(actorId))
                .ReturnsAsync((int id) => id == actorId ? repoActor : null);

            actorRepository
                .Setup(repository => repository.Update(It.IsAny<Actor>()))
                .Callback((Actor a) => repoActor = a);

            var unitOfWork = new Mock<IUnitOfWork>();

            unitOfWork
                .SetupGet(uow => uow.Actors)
                .Returns(actorRepository.Object);

            unitOfWork
                .Setup(uow => uow.CompleteAsync())
                .Returns(Task.CompletedTask);

            ActorService service = new(unitOfWork.Object);

            ActorUpdateDto actor = new()
            {
                Name = "Qwe Rty",
                BirthYear = 1987
            };

            await service.Update(actorId, actor);

            ActorWithMoviesDto result = await service.Get(actorId);
            Assert.Equal(actor.Name, result.Name);
            Assert.Equal(actor.BirthYear, result.BirthYear);
        }

        [Fact]
        public async Task TestDeleteActor()
        {
            int actorId = 1;
            Actor? repoActor = new()
            {
                Id = actorId,
                Name = "Abc Def",
                BirthYear = 1987
            };

            var actorRepository = new Mock<IActorRepository>();

            actorRepository
                .Setup(repository => repository.GetAsync(actorId))
                .ReturnsAsync((int id) => id == actorId ? repoActor : null);

            actorRepository
                .Setup(repository => repository.GetDetailedAsync(actorId))
                .ReturnsAsync((int id) => id == actorId ? repoActor : null);

            actorRepository
                .Setup(repository => repository.Remove(repoActor))
                .Callback(() => repoActor = null);

            var unitOfWork = new Mock<IUnitOfWork>();

            unitOfWork
                .SetupGet(uow => uow.Actors)
                .Returns(actorRepository.Object);

            unitOfWork
                .Setup(uow => uow.CompleteAsync())
                .Returns(Task.CompletedTask);

            ActorService service = new(unitOfWork.Object);

            await service.Remove(actorId);

            await Assert.ThrowsAsync<HttpResponseException>(async () => await service.Get(actorId));
        }
    }
}
