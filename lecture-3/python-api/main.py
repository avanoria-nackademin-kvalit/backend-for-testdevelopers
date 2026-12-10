from fastapi import FastAPI, Response, status

from temperature_measurement import TemperatureMeasurement
from measurement_service import MeasurementService

app = FastAPI()
service = MeasurementService()

@app.post("/api/temperature", status_code=status.HTTP_201_CREATED, response_model=TemperatureMeasurement)
def add_measurement(measurement: TemperatureMeasurement, response: Response):
    created = service.add(measurement)

    if created is None:
        return Response(status_code = status.HTTP_409_CONFLICT)

    response.headers["Location"] = f"/api/temperature/{created.id}"
    return created
    

@app.get("/api/temperature", response_model = TemperatureMeasurement | list[TemperatureMeasurement])
def get_items(id: str | None = None):
    if id is None:
        return service.get_all()

    measurement = service.get_by_id(id)
    if measurement is None:
        return Response(status_code=status.HTTP_404_NOT_FOUND)

    return measurement


@app.get("/api/temperature/{id}", response_model = TemperatureMeasurement)
def get_items(id: str | None = None):
    measurement = service.get_by_id(id)
    if measurement is None:
        return Response(status_code=status.HTTP_404_NOT_FOUND)

    return measurement