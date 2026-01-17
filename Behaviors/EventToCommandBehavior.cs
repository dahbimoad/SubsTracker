using System.Reflection;
using System.Windows.Input;

namespace SubsTracker.Behaviors;

/// <summary>
/// Behavior that converts an event to a command.
/// </summary>
public class EventToCommandBehavior : Behavior<VisualElement>
{
    public static readonly BindableProperty EventNameProperty =
        BindableProperty.Create(nameof(EventName), typeof(string), typeof(EventToCommandBehavior));

    public static readonly BindableProperty CommandProperty =
        BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(EventToCommandBehavior));

    public static readonly BindableProperty CommandParameterProperty =
        BindableProperty.Create(nameof(CommandParameter), typeof(object), typeof(EventToCommandBehavior));

    public string EventName
    {
        get => (string)GetValue(EventNameProperty);
        set => SetValue(EventNameProperty, value);
    }

    public ICommand Command
    {
        get => (ICommand)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    public object CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    private Delegate? _eventHandler;
    private EventInfo? _eventInfo;

    protected override void OnAttachedTo(VisualElement bindable)
    {
        base.OnAttachedTo(bindable);
        RegisterEvent(bindable);
    }

    protected override void OnDetachingFrom(VisualElement bindable)
    {
        UnregisterEvent(bindable);
        base.OnDetachingFrom(bindable);
    }

    private void RegisterEvent(VisualElement bindable)
    {
        if (string.IsNullOrWhiteSpace(EventName))
            return;

        _eventInfo = bindable.GetType().GetEvent(EventName);
        if (_eventInfo == null)
            return;

        var methodInfo = typeof(EventToCommandBehavior).GetMethod(nameof(OnEvent), 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        
        if (methodInfo == null || _eventInfo.EventHandlerType == null)
            return;

        _eventHandler = Delegate.CreateDelegate(_eventInfo.EventHandlerType, this, methodInfo);
        _eventInfo.AddEventHandler(bindable, _eventHandler);
    }

    private void UnregisterEvent(VisualElement bindable)
    {
        if (_eventHandler == null || _eventInfo == null)
            return;

        _eventInfo.RemoveEventHandler(bindable, _eventHandler);
        _eventHandler = null;
        _eventInfo = null;
    }

    private void OnEvent(object? sender, EventArgs e)
    {
        if (Command == null || !Command.CanExecute(CommandParameter))
            return;

        Command.Execute(CommandParameter);
    }
}
