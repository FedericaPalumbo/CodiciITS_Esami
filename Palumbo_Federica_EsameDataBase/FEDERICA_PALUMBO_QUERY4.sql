--4. L’elenco dei viaggi più richiesti con la media di numero di giorni per viaggio
Select Destinazione,Count(*) as NumVolteDestinazioneRichiesta,SUM(DateDiff(DAY,GiornoPartenza,GiornoArrivo)+1)/COUNT(*) from tblViaggi
Group by Destinazione
Order by Count(*)  DESC


