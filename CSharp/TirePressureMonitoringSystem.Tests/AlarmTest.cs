using Xunit;

namespace TDDMicroExercises.TirePressureMonitoringSystem
{
    public class TestSensor : ISensor
    {
        private readonly double _pressureValue;
        public TestSensor(double pressureValue) => _pressureValue = pressureValue;
        public double PopNextPressurePsiValue() => _pressureValue;
    }

    public class AlarmTest
    {
        [Fact]
        public void Foo()
        {
            Alarm alarm = new Alarm(new TestSensor(17));
            Assert.False(alarm.AlarmOn);
        }

        [Fact]
        public void AlarmOnWhenPressureIsTooLow()
        {
            Alarm alarm = new Alarm(new TestSensor(16));
            alarm.Check();
            Assert.True(alarm.AlarmOn);
        }

        [Fact]
        public void AlarmOnWhenPressureIsTooHigh()
        {
            Alarm alarm = new Alarm(new TestSensor(25));
            alarm.Check();
            Assert.True(alarm.AlarmOn);
        }

        [Fact]
        public void AlarmOffWhenPressureIsNormal()
        {
            Alarm alarm = new Alarm(new TestSensor(19));
            alarm.Check();
            Assert.False(alarm.AlarmOn);
        }
    }
}