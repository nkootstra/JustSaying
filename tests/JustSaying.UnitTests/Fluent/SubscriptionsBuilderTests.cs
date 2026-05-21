using JustSaying.AwsTools.QueueCreation;
using JustSaying.Fluent;
using JustSaying.Messaging.Channels.Receive;
using JustSaying.Messaging.MessageSerialization;
using JustSaying.Messaging.Monitoring;
using JustSaying.Models;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace JustSaying.UnitTests.Fluent;

public class SubscriptionsBuilderTests
{
    [Test]
    public void WithCustomSubscription_ConfigureConfiguresCustomSubscription()
    {
        var bus = new JustSaying.JustSayingBus(
            Substitute.For<IMessagingConfig>(),
            new NewtonsoftSerializationFactory(),
            new MessageReceivePauseSignal(),
            Substitute.For<ILoggerFactory>(),
            Substitute.For<IMessageMonitor>());
        var serviceResolver = Substitute.For<IServiceResolver>();
        var handlerResolver = Substitute.For<IHandlerResolver>();
        var creator = Substitute.For<IVerifyAmazonQueues>();
        var proxy = Substitute.For<JustSaying.AwsTools.IAwsClientFactoryProxy>();
        var loggerFactory = Substitute.For<ILoggerFactory>();
        var subscriptionBuilder = Substitute.For<ISubscriptionBuilder<Message>>();

        var parent = new MessagingBusBuilder()
            .Services(services => services.WithHandlerResolver(handlerResolver));
        var subscriptionsBuilder = new SubscriptionsBuilder(parent)
            .WithCustomSubscription(subscriptionBuilder);

        subscriptionsBuilder.Configure(bus, serviceResolver, creator, proxy, loggerFactory);

        subscriptionBuilder.Received(1).Configure(bus, handlerResolver, serviceResolver, creator, proxy, loggerFactory);
    }
}
