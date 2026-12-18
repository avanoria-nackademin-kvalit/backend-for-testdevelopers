from py_web_api.models.measurement import Measurement


class MeasurementService:
    def __init__(self) -> None:
        self._measurements: list[Measurement] = []

    def add_temperature_measurement(self, measurement: Measurement) -> int:
        self._measurements.append(measurement)
        return 201

    def get_temperature_history(self) -> list[Measurement]:
        return self._measurements.copy()

    def get_latest_temperature(self) -> tuple[int, Measurement | None]:
        if not self._measurements:
            return 404, None

        latest = max(reversed(self._measurements), key=lambda m: m.timestamp)
        return 200, latest
