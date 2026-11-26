using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.CoordSys.Common.Models.CoordSys
{
    public abstract class WellUpdateObserverViewModel 
    {
        protected IEventAggregator _eventAggregator;
        protected SubscriptionToken _currentWellUpdatedEventToken;
        protected SubscriptionToken _currentWellInstanceChangedEventToken;
      //  private IActiveService _activeService;

        private Well _currentWell;
        public WellUpdateObserverViewModel() { }

        //public WellUpdateObserverViewModel(IEventAggregator eventAggregator)
        //{
        //    _eventAggregator = eventAggregator;
        //    _activeService = ServiceLocator.Current.GetInstance<IActiveService>();

        //    _eventAggregator.GetEvent<ActiveWellChangedEvent>().SubscribeAfterUnsubscribe(OnActiveWellChanged);
        //}

        private void OnActiveWellChanged(Well well)
        {
            //SubscribeUpdateEvent(well);
          //  RaisePropertyChanged(() => CurrentWell);
        }


        //Rick; made the CurrentWell property virtual, because some of the derrived classes need to get the currentwell from the active service.
        //but there are some views where getting the well from the active service would break the code. 
        //When have more time, need to go through all the views and fix
        public virtual Well CurrentWell { get { return _currentWell; } }

        //{
        //    get { return _activeService.ActiveWell; }
        //    private set
        //    {
        //        if (_currentWell != value)
        //        {
        //            _currentWell = value;
        //           // SubscribeUpdateEvent(value);
        //          //  RaisePropertyChanged(() => CurrentWell);

        //        }
        //    }
        //}

        //private void SubscribeUpdateEvent(Well well)
        //{
        //    if (_currentWellUpdatedEventToken != null)
        //    {
        //        _eventAggregator.GetEvent<WellUpdatedEvent>().Unsubscribe(_currentWellUpdatedEventToken);
        //    }
        //    _currentWellUpdatedEventToken = _eventAggregator.GetEvent<WellUpdatedEvent>().Subscribe(OnWellUpdated, (w => w != null && well != null && w.WellId == well.Id));

        //    if (_currentWellInstanceChangedEventToken != null)
        //    {
        //        _eventAggregator.GetEvent<WellInstanceChangedEvent>().Unsubscribe(_currentWellInstanceChangedEventToken);
        //    }
        //    if (well != null)
        //    {
        //        _currentWellInstanceChangedEventToken = _eventAggregator.GetEvent<WellInstanceChangedEvent>().Subscribe(OnWellInstanceChanged, (w => w != null && w.WellId == well.Id));
        //    }
        //}

        //public virtual void OnWellUpdated(WellUpdatedEventArgs e)
        //{
        //    if (e.IsValid)
        //    {

        //        this.WellPropertyChangeAction(e);

        //    }
        //}

        //public virtual void OnWellInstanceChanged(WellInstanceChangedEventArgs e)
        //{
        //    if (e.IsValid)
        //    {

        //        this.WellInstanceChangeAction(e);

        //    }
        //}

        //protected abstract void WellInstanceChangeAction(WellInstanceChangedEventArgs e);

        //protected abstract void WellPropertyChangeAction(WellUpdatedEventArgs e);
    }
}
