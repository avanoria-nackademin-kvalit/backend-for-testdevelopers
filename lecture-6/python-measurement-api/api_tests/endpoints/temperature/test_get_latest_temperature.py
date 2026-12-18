from datetime import UTC, datetime, timedelta
from decimal import Decimal

from api_tests.endpoints.temperature.api_test_base import ApiTestBase
from py_web_api.models.measurement import Measurement

class GetLatestTemperatureTests(ApiTestBase):
    endpoint = "/api/measurements/temperature"
    latest_endpoint = f"{endpoint}/latest"

    async def test_should_return_not_found_when_no_measurements_exist(self):
        response = await self.client.get(self.latest_endpoint)

        self.assertEqual(response.status_code, 404)
        self.assertEqual(response.content, b"")

    async def test_should_return_latest_measurement_when_multiple_measurements_exist(self):
        now = datetime.now(UTC)
        
        expected = Measurement(deviceId="test-device-1", value=Decimal(22.5), unit="°C", timestamp=now)
        older = Measurement(deviceId="test-device-1", value=Decimal(20.5), unit="°C", timestamp=now - timedelta(minutes=5))
        
        first = await self.client.post(self.endpoint, json=expected.model_dump(mode="json"))
        second = await self.client.post(self.endpoint, json=older.model_dump(mode="json"))
        self.assertEqual(first.status_code, 201)
        self.assertEqual(second.status_code, 201)

        response = await self.client.get(self.latest_endpoint)
        self.assertEqual(response.status_code, 200)

        measurement = response.json()
        self.assertEqual(measurement["deviceId"], expected.device_id)
        self.assertEqual(measurement["value"], expected.value)
        self.assertEqual(measurement["unit"], expected.unit)
        self.assertEqual(datetime.fromisoformat(measurement["timestamp"]), now)