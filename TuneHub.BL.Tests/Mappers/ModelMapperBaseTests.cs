using System;
using System.Collections.Generic;
using System.Linq;
using TuneHub.BL.Mappers;
using Xunit;

namespace TuneHub.BL.Tests.Mappers;

// Dummy entity a model for test
public class DummyEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class DummyListModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class DummyDetailModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class DummyModelMapper : ModelMapperBase<DummyEntity, DummyListModel, DummyDetailModel>
{
    public override DummyListModel MapToListModel(DummyEntity? entity)
    {
        if (entity == null) return new DummyListModel();
        return new DummyListModel { Id = entity.Id, Name = entity.Name };
    }

    public override DummyDetailModel MapToDetailModel(DummyEntity entity)
    {
        return new DummyDetailModel { Id = entity.Id, Name = entity.Name };
    }

    public override DummyEntity MapToEntity(DummyDetailModel model)
    {
        return new DummyEntity { Id = model.Id, Name = model.Name };
    }
}

public class ModelMapperBaseTests
{
    private readonly DummyModelMapper _mapper = new();

    [Fact]
    public void MapToListModel_ListOfEntities_ReturnsMappedList()
    {
        // Arrange
        var entities = new List<DummyEntity>
        {
            new() { Id = Guid.NewGuid(), Name = "A" },
            new() { Id = Guid.NewGuid(), Name = "B" }
        };

        // Act
        var result = _mapper.MapToListModel(entities).ToList();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("A", result[0].Name);
        Assert.Equal("B", result[1].Name);
    }

    [Fact]
    public void MapToEntity_FromDetailModel_ReturnsCorrectEntity()
    {
        var detail = new DummyDetailModel { Id = Guid.NewGuid(), Name = "Test" };
        var entity = _mapper.MapToEntity(detail);

        Assert.Equal(detail.Id, entity.Id);
        Assert.Equal(detail.Name, entity.Name);
    }

    [Fact]
    public void MapToDetailModel_FromEntity_ReturnsCorrectDetail()
    {
        var entity = new DummyEntity { Id = Guid.NewGuid(), Name = "Test" };
        var detail = _mapper.MapToDetailModel(entity);

        Assert.Equal(entity.Id, detail.Id);
        Assert.Equal(entity.Name, detail.Name);
    }
}
