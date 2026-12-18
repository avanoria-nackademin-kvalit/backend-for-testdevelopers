from datetime import datetime, UTC
from decimal import Decimal

from api_tests.endpoints.temperature.api_test_base import ApiTestBase
from py_web_api.models.measurement import Measurement

class GetTemperatureHistoryTests(ApiTestBase):
    endpoint = "/api/measurements/temperature"

    async def test_should_return_empty_collection_when_no_measurements_exist(self):
        response = await self.client.get(self.endpoint)

        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json(), [])

    async def test_should_return_collection_when_measurements_exist(self):

        now = datetime.now(UTC)
        expected = Measurement(deviceId="test-device-1", value=Decimal(22.5), unit="°C", timestamp=now)
        created = await self.client.post(self.endpoint, json=expected.model_dump(mode="json"))
        self.assertEqual(created.status_code, 201)
        
        response = await self.client.get(self.endpoint)      
        self.assertEqual(response.status_code, 200)

        measurements = response.json()
        self.assertEqual(len(measurements), 1)

        measurement = measurements[0]
        self.assertEqual(measurement["deviceId"], expected.device_id)
        self.assertEqual(measurement["value"], expected.value)
        self.assertEqual(measurement["unit"], expected.unit)
        self.assertEqual(datetime.fromisoformat(measurement["timestamp"]), now)