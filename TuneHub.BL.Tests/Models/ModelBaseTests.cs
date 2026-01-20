using System.ComponentModel;
using TuneHub.BL.Models;
using Xunit;

namespace TuneHub.BL.Tests.Models;

public class ModelBaseTests
{
    private record TestModel : ModelBase
    {
        private string _name = string.Empty;
        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged();
            }
        }
    }

    [Fact]
    public void OnPropertyChanged_ShouldRaisePropertyChangedEvent()
    {
        // Arrange
        var model = new TestModel();
        bool eventRaised = false;
        string? propertyName = null;

        model.PropertyChanged += (sender, args) =>
        {
            eventRaised = true;
            propertyName = args.PropertyName;
        };

        // Act
        model.Name = "New Name";

        // Assert
        Assert.True(eventRaised);
        Assert.Equal(nameof(TestModel.Name), propertyName);
    }
}
