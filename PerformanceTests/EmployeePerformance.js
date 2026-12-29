
import http from 'k6/http';
import { check, sleep } from 'k6';

// 1. API Base URL
const BASE_URL = 'http://localhost:5078';

// 2. Performance Test Configuration
export const options = {
    vus: 100,
    duration: '30s'
};

// 3. Default Test Function
export default function () {

    // Test Case 1: Get All Employees
    const response = http.get(`${BASE_URL}/api/employees`);

    // Check API Response
    check(response, {

        'Status code is 200':
            (r) => r.status === 200,

        'Response time below 1000ms':
            (r) => r.timings.duration < 1000,

        'Response is JSON':
            (r) => r.headers['Content-Type']?.includes('application/json')

    });

    // Wait 1 second
    sleep(1);
}
