using DevExpress.Data.Filtering;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Model;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Persistent.Validation;
using DevExpress.Xpo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Testy2220.Module.BusinessObjects
{
    [DefaultClassOptions]
    //[ImageName("BO_Contact")]
    [DefaultProperty("Nazwa")]
    //[DefaultListViewOptions(MasterDetailMode.ListViewOnly, false, NewItemRowPosition.None)]
    //[Persistent("DatabaseTableName")]
    // Specify more UI options using a declarative approach (https://docs.devexpress.com/eXpressAppFramework/112701/business-model-design-orm/data-annotations-in-data-model).
    public class Test : BaseObject
    { // Inherit from a different class to provide a custom primary key, concurrency and deletion behavior, etc. (https://docs.devexpress.com/eXpressAppFramework/113146/business-model-design-orm/business-model-design-with-xpo/base-persistent-classes).
        // Use CodeRush to create XPO classes and properties with a few keystrokes.
        // https://docs.devexpress.com/CodeRushForRoslyn/118557
        public Test(Session session)
            : base(session)
        {
        }
        public override void AfterConstruction()
        {
            base.AfterConstruction();
            // Place your initialization code here (https://docs.devexpress.com/eXpressAppFramework/112834/getting-started/in-depth-tutorial-winforms-webforms/business-model-design/initialize-a-property-after-creating-an-object-xpo?v=22.1).
        }

        private string _nazwa;
        public string Nazwa
        {
            get { return _nazwa; }
            set { SetPropertyValue(nameof(Nazwa), ref _nazwa, value); }
        }


        [Association("Test-Zadanie"), DevExpress.Xpo.Aggregated]
        public XPCollection<TestZadanie> Zadania
        {
            get { return GetCollection<TestZadanie>(nameof(Zadania)); }
        }

        [NonPersistent]

        public IList<Opeartor> OperatorzyDistinct
        {
            get
            {
                // Pobieramy wszystkie zadania danego Test
                // i wyciągamy operatorów z relacji Zadanie → Operatorzy
                // następnie robimy DISTINCT po kluczu OID
                return Zadania
                    .SelectMany(z => z.Operatorzy)
                    .GroupBy(op => op.Oid)
                    .Select(g => g.First())
                    .ToList();
            }
        }

        [NonPersistent]
        [VisibleInDetailView(true)]
        [VisibleInListView(false)]
        [Browsable(false)]
        public IList<OperatorZadanie> OperatorzyZadania
        {
            get
            {
                var result = new List<OperatorZadanie>();

                var grouped = Zadania
                    .SelectMany(z => z.Operatorzy.Select(op => new { Zadanie = z, Operator = op }))
                    .GroupBy(x => x.Operator.Oid);   // grupujemy po Oid operatora

                foreach (var group in grouped)
                {
                    var item = new OperatorZadanie
                    {
                        Operator = group.First().Operator,
                        Zadania = group.Select(g => g.Zadanie).ToList()
                    };

                    // Oid jest już ustawiony automatycznie w bazowej klasie NonPersistentLiteObject
                    result.Add(item);
                }

                return result;
            }
        }



        //[Action(Caption = "My UI Action", ConfirmationMessage = "Are you sure?", ImageName = "Attention", AutoCommit = true)]
        //public void ActionMethod() {
        //    // Trigger a custom business logic for the current record in the UI (https://docs.devexpress.com/eXpressAppFramework/112619/ui-construction/controllers-and-actions/actions/how-to-create-an-action-using-the-action-attribute).
        //    this.PersistentProperty = "Paid";
        //}
    }

    [DomainComponent] // mówi XAF-owi: to jest obiekt niepersystentny
    public class OperatorZadanie : NonPersistentLiteObject
    {
        // UWAGA: NonPersistentLiteObject ma już klucz Oid (Guid) z atrybutem Key.
        // Nie dodawaj tu żadnego własnego [Key].

        public OperatorZadanie()
        {
            Zadania = new List<TestZadanie>();
        }

        public Opeartor Operator { get; set; }

        public IList<TestZadanie> Zadania { get; set; }
    }
}