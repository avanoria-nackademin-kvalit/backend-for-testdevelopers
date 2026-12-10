from temperature_measurement import TemperatureMeasurement

class MeasurementService:
    def __init__(self) -> None:
        self._measurements: list[TemperatureMeasurement] = []

    def add(self, measurement: TemperatureMeasurement) -> TemperatureMeasurement | None:
        if any(x.id == measurement.id for x in self._measurements):
            return None

        self._measurements.append(measurement)
        return measurement

    def get_all(self) -> list[TemperatureMeasurement]:
        return self._measurements.copy()

    def get_by_id(self, id: str) -> TemperatureMeasurement | None:
        return next((x for x in self._measurements if x.id == id), None)
