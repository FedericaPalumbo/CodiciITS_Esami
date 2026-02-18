--3. La percentuale di giorni di utilizzo di ogni pulman (su totale viaggi)
-- TOTALE GIORNI
--Select SUM(DateDiff(DAY,GiornoPartenza,GiornoArrivo)+1) from tblViaggi
Select MezzoID,SUM(DateDiff(DAY,GiornoPartenza,GiornoArrivo)+1)*100.0/(Select SUM(DateDiff(DAY,GiornoPartenza,GiornoArrivo)+1) from tblViaggi) as PercentualeGiorni from tblViaggi
Group by MezzoID
