using Microsoft.Practices.Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Infrastructure.Extensions
{
    public static class CompositePresentationEventExtension
    {
        public static SubscriptionToken SubscribeAfterUnsubscribe<Tpayload>(this CompositePresentationEvent<Tpayload> presentationEvent, Action<Tpayload> action)
        {
            presentationEvent.Unsubscribe(action);
            return presentationEvent.Subscribe(action);
        }

        public static SubscriptionToken SubscribeAfterUnsubscribe<Tpayload>(this CompositePresentationEvent<Tpayload> presentationEvent, Action<Tpayload> action, ThreadOption threadOption, bool keepSubscribeReferenceAlive, Predicate<Tpayload> expression)
        {
            presentationEvent.Unsubscribe(action);
            return presentationEvent.Subscribe(action, threadOption, keepSubscribeReferenceAlive, expression);
        }

        public static SubscriptionToken SubscribeAfterUnsubscribe<Tpayload>(this CompositePresentationEvent<Tpayload> presentationEvent, Action<Tpayload> action, ThreadOption threadOption)
        {
            presentationEvent.Unsubscribe(action);
            return presentationEvent.Subscribe(action, threadOption);
        }

        public static SubscriptionToken SubscribeAfterUnsubscribe<Tpayload>(this CompositePresentationEvent<Tpayload> presentationEvent, Action<Tpayload> action, bool keepSubscribeReferenceAlive)
        {
            presentationEvent.Unsubscribe(action);
            return presentationEvent.Subscribe(action, keepSubscribeReferenceAlive);
        }

    }
}
