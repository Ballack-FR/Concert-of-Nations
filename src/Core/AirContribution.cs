namespace Concert {
    // Value semantics keep the accepted quote independent of later map previews.
    // Old, money-only contracts deserialize to the default value.
    struct AirContribution {
        public int Population,InfluenceRaw;
        public ulong Source;
        public bool Strategic;
        internal bool Valid=>Population>=0 && Population<int.MaxValue/1000 && InfluenceRaw>=0 &&
            (Population>0)==(Source!=0);
        internal bool Same(AirContribution b)=>Population==b.Population && InfluenceRaw==b.InfluenceRaw &&
            Source==b.Source && Strategic==b.Strategic;
        internal bool Available(int freePeople,int freeInfluenceRaw)=>Valid &&
            (Population==0 || freePeople>Population) && (InfluenceRaw==0 || freeInfluenceRaw>=InfluenceRaw);

        // All balances are native fixed-point values, including population.
        internal bool Settled(int peopleBefore,int peopleAfter,int influenceBefore,int influenceAfter,
            int hostPeopleBefore,int hostPeopleAfter,int hostInfluenceBefore,int hostInfluenceAfter)=>
            Valid && (long)peopleBefore-peopleAfter==1000L*Population &&
            (long)influenceBefore-influenceAfter==InfluenceRaw &&
            (Population==0 || peopleAfter>=1000) && (InfluenceRaw==0 || influenceAfter>=0) &&
            hostPeopleBefore==hostPeopleAfter && hostInfluenceBefore==hostInfluenceAfter;
    }
}
