public interface ISlowable
{
  void ApplySlow(float slowPercentage);
  void ApplySlow(float slowPercentage, int slowTime);
  void RemoveSlow(SlowSource slowSource);
}