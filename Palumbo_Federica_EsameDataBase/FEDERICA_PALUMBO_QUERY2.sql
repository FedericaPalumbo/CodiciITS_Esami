--2. Il numero di viaggi e il totale di giorni di impegno per ogni mezzo
Select MezzoID,Count(*) as NumeroViaggi,SUM(DateDiff(DAY,GiornoPartenza,GiornoArrivo)+1) as GiorniDiViaggio from tblViaggi
Group by MezzoID