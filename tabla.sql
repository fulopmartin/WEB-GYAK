

CREATE TABLE `klub` (
  `COL 1` varchar(2) DEFAULT NULL,
  `COL 2` varchar(20) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;

--
-- A tábla adatainak kiíratása `klub`
--

INSERT INTO `klub` (`COL 1`, `COL 2`) VALUES
('id', 'csapatnev'),
('1', 'Vasas FC'),
('2', 'Ferencvárosi TC'),
('3', 'Puskás Akadémia FC'),
('4', 'Debreceni VSC'),
('5', 'Budapest Honvéd FC'),
('6', 'Szombathelyi Haladás'),
('7', 'Paksi FC'),
('8', 'Mezőkövesd Zsóry FC'),
('9', 'Diósgyőri VTK'),
('10', 'Újpest FC'),
('11', 'Balmazújváros FC'),
('12', 'Videoton FC');

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `labdarugo`
--

CREATE TABLE `poszt` (
  `COL 1` varchar(2) DEFAULT NULL,
  `COL 2` varchar(23) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;

--
-- A tábla adatainak kiíratása `poszt`
--

INSERT INTO `poszt` (`COL 1`, `COL 2`) VALUES
('id', 'nev'),
('1', 'bal oldali védő'),
('2', 'jobb oldali középpályás'),
('3', 'bal szélső'),
('4', 'védekező középpályás'),
('5', 'bal oldali középpályás'),
('6', 'belső középpályás'),
('7', 'jobb szélső'),
('8', 'jobb oldali védő'),
('9', 'kapus'),
('10', 'középcsatár'),
('11', 'középső védő'),
('12', 'támadó középpályás'),
('13', 'hátravont csatár'),
('14', 'jobboldali védő'),
('id', 'csapatnev'),
('1', 'Vasas FC'),
('2', 'Ferencvárosi TC'),
('3', 'Puskás Akadémia FC'),
('4', 'Debreceni VSC'),
('5', 'Budapest Honvéd FC'),
('6', 'Szombathelyi Haladás'),
('7', 'Paksi FC'),
('8', 'Mezőkövesd Zsóry FC'),
('9', 'Diósgyőri VTK'),
('10', 'Újpest FC'),
('11', 'Balmazújváros FC'),
('12', 'Videoton FC');

--
-- Indexek a kiírt táblákhoz
--

--
-- A tábla indexei `labdarugo`
--
ALTER TABLE `labdarugo`
  ADD PRIMARY KEY (`id`);

--
-- A kiírt táblák AUTO_INCREMENT értéke
--

--
-- AUTO_INCREMENT a táblához `labdarugo`
--
ALTER TABLE `labdarugo`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=321;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
