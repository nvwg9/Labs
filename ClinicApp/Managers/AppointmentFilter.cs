using ClinicApp.Models;

namespace ClinicApp.Managers;

public class AppointmentFilter
{
    private Func<Appointment, bool>? _predicate;

    public AppointmentFilter Add(Func<Appointment, bool> predicate)
    {
        Func<Appointment, bool>? current = _predicate;
        _predicate = current == null ? predicate : a => current(a) && predicate(a);
        return this;
    }

    public AppointmentFilter And(Func<Appointment, bool> predicate)
    {
        return Add(predicate);
    }

    public AppointmentFilter Or(Func<Appointment, bool> predicate)
    {
        Func<Appointment, bool>? current = _predicate;
        _predicate = current == null ? predicate : a => current(a) || predicate(a);
        return this;
    }

    public AppointmentFilter Negate()
    {
        Func<Appointment, bool>? current = _predicate;
        if (current != null)
        {
            _predicate = a => !current(a);
        }

        return this;
    }

    public IEnumerable<Appointment> Apply(IEnumerable<Appointment> source)
    {
        Func<Appointment, bool>? current = _predicate;
        return current == null ? source : source.Where(current);
    }

    public void Reset()
    {
        _predicate = null;
    }
}
