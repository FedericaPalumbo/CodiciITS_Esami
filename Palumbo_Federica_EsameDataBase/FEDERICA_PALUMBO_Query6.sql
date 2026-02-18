CREATE OR ALTER FUNCTION dbo.DisponibilitaViaggio
(
    @DataPartenza DATE,
    @DataArrivo DATE
)
RETURNS @Risultato TABLE
(
    MezzoID INT,
    Descrizione VARCHAR(50),
    NumPosti INT,
    CodiceFiscaleAutista NVARCHAR(16),
    Nome VARCHAR(50),
    Cognome VARCHAR(50)
)
AS
BEGIN
    
    INSERT INTO @Risultato (MezzoID, Descrizione, NumPosti)
    SELECT tblMezzi.MezzoID,Descrizione, NumPosti
    FROM tblMezzi 
    LEFT JOIN tblViaggi
        ON tblMezzi.MezzoID = tblViaggi.MezzoID
        AND NOT (tblViaggi.GiornoArrivo < @DataPartenza OR tblViaggi.GiornoPartenza > @DataArrivo)
    WHERE tblViaggi.MezzoID IS NOT NULL;
 
    INSERT INTO @Risultato (CodiceFiscaleAutista, Nome, Cognome)
    SELECT tblAutisti.CodiceFiscaleAutista, tblAutisti.Nome, tblAutisti.Cognome
    FROM tblAutisti 
    LEFT JOIN tblViaggi 
        ON tblAutisti.CodiceFiscaleAutista = tblViaggi.CodiceFiscaleAutista
        AND NOT (tblViaggi.GiornoArrivo < @DataPartenza OR tblViaggi.GiornoPartenza > @DataArrivo)
    WHERE tblViaggi.CodiceFiscaleAutista IS NOT NULL;

    RETURN
END

GO

SELECT * FROM dbo.DisponibilitaViaggio('2023-01-19', '2023-01-20');