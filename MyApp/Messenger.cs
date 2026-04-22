using CommunityToolkit.Mvvm.Messaging.Messages;

namespace MyApp;

public class PageForwardObjectMessage<T>(T value) : ValueChangedMessage<T>(value);
public class PageReturnObjectMessage<T>(T value) : ValueChangedMessage<T>(value);