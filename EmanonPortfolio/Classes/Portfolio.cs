//   ---------------------------------------------------------------------------------------------------------
//   Bestand       : Portfolio.cs
//   Doel          : Definiëren het porfolio object met de bijbehorende methodes en eigenschappen.
//   Copyright (c) : Emanon BV, 2025
//   Aanpassingen  :
//   2025-06-26/001: Nieuw. (Sofie)
//   ---------------------------------------------------------------------------------------------------------

using System.Text.RegularExpressions;
using System.Transactions;

namespace Emanon_Portfolio.Classes
  
{
    public class Portfolio
    {
        #region Objectkenmerken
        // ---------------------------------------------------------------------------------------------------
        // Kenmerk: Transactions
        // Doel   : De lijst met transacties binnen het portfolio.
        // ---------------------------------------------------------------------------------------------------
        public List<Transaction> Transactions { get; private set; }
        #endregion


        #region Afgeleide kenmerken
        // ---------------------------------------------------------------------------------------------------
        // Kenmerk: TotalNumber
        // Doel   : Opleveren van het totaal aantal aandelen in het portfolio op basis van de bovenstaande
        //          lijst met transacties, onafhankelijk van transactiedatum.
        // ---------------------------------------------------------------------------------------------------
        public int TotalNumber
        {
            get
            {
                int totaal = 0;

                foreach (Transaction t in Transactions)
                {
                    totaal = totaal + t.NumberShares;
                }

                return totaal;
            }
        }
        


        // ---------------------------------------------------------------------------------------------------
        // Methode: TotalValue
        // Doel   : Opleveren van de totale waarde van alle aandelen in het portfolio op basis van de
        //          bovenstaande lijst met transacties, onafhankelijk van transactiedatum.
        // TODO   : Dit kenmerk kent een optionele parameter pNumberDecimals die bepaalt op hoeveel decimalen
        //          de waarde wordt afgerond, indien null wordt de waarde niet afgerond.
        // ---------------------------------------------------------------------------------------------------
        public decimal TotalValue(int? pNumberDecimals = 2)
        {
            decimal totaal = 0;

            foreach (Transaction t in Transactions)
            {
                totaal = totaal + (t.NumberShares * t.SharesRate);
            }

            if (pNumberDecimals != null)
            {
                totaal = Math.Round(totaal, (int)pNumberDecimals);
            }

            return totaal;

        }


        // ---------------------------------------------------------------------------------------------------
        // Methode: NumberOnDate
        // Doel   : Opleveren van het aantal aandelen in het portfolio op de gegeven datum.
        // TODO   : Dit kenmerk kent een optionele parameter pShareTypes, indien deze parameter gevuld is
        //          dienen alleen transacties met een ShareType in de lijst meegenomen te worden in
        //          de berekening van het aantal aandelen.
        // ---------------------------------------------------------------------------------------------------
        public int NumberOnDate(DateTime pSelectionDate
                              , List<Constants.ShareType>? pShareTypes = null)
        {
            int totaal = 0;

            foreach (Transaction t in Transactions)
            {
                if (t.TransactionDate <= pSelectionDate)
                {
                    if (pShareTypes == null || pShareTypes.Contains(t.ShareType))
                    {
                        totaal = totaal + t.NumberShares;
                    }
                }
            }

            return totaal;
        }


        // ---------------------------------------------------------------------------------------------------
        // Methode: ValueOnDate
        // Doel   : Opleveren van de waarde van de aandelen in het portfolio op de gegeven datum.
        // TODO   : Dit kenmerk kent een optionele parameter pNumberDecimals die bepaalt op hoeveel decimalen
        //          de waarde wordt afgerond, indien null wordt de waarde niet afgerond.
        //          Ook kent het kenmerk een optionele parameter pShareTypes, indien deze parameter gevuld is
        //          dienen alleen transacties met een ShareType in de lijst meegenomen te worden
        //          in de berekening van de waarde van de aandelen.
        // ---------------------------------------------------------------------------------------------------
        public decimal ValueOnDate(DateTime pSelectionDate
                                 , int? pNumberDecimals = 2
                                 , List<Constants.ShareType>? pShareTypes = null)
        {
            decimal totaal = 0;

            foreach (Transaction t in Transactions)
            {
                if (t.TransactionDate <= pSelectionDate)
                {
                    if (pShareTypes == null || pShareTypes.Contains(t.ShareType))
                    {
                        totaal = totaal + (t.NumberShares * t.SharesRate);
                    }
                }
            }

            if (pNumberDecimals != null)
            {
                totaal = Math.Round(totaal, (int)pNumberDecimals);
            }

            return totaal;
        }
        #endregion


        #region Constructor
        // ---------------------------------------------------------------------------------------------------
        // Methode   : Portfolio
        // Doel      : Het initieren van een nieuw Portfolio object met de meegegeven transacties.
        // ---------------------------------------------------------------------------------------------------
        public Portfolio(List<Transaction> pTransactions)
        {
            Transactions = pTransactions;
        }
        #endregion
    }
}
