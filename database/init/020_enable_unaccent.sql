-- Habilita a função unaccent(), usada nas pesquisas por termo (insumo, serviço)
-- para que a busca ignore acentuação (ex.: "oleo" encontra "óleo").
CREATE EXTENSION IF NOT EXISTS unaccent;
